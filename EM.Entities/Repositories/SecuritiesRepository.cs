using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Securities.Enums.Extensions;
using EM.DTO.Documents.Enums;
using EM.Entities.Enums;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using Hangfire;
using LinqKit;
using NewRelic.Api.Agent;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.Repositories
{
    public class SecuritiesRepository : SessionInfoRepository, ISecuritiesRepository
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<SecuritiesRepository>();
        private static IXignite _xignite;

        private readonly IUserRepository userRepository;
        private readonly SecurityEnumTranslator securityEnumTranslator;
        private readonly BlackoutPeriodElectionTranslator blackoutTrxTranslator;
        private readonly IFeatureRepository featureRepository;
        private readonly ICompanyRepository companyRepository;
        private readonly IDocumentManagementRepository documentManagementRepository;

        public SecuritiesRepository(
            IUserRepository userRepository,
            IOracleContext databaseContext,
            IXignite xignite,
            SecurityEnumTranslator securityEnumTranslator,
            BlackoutPeriodElectionTranslator blackoutTrxTranslator,
            IFeatureRepository featureRepository,
            ICompanyRepository companyRepository,
            IDocumentManagementRepository documentManagementRepository
            ) : base(databaseContext)
        {
            this.userRepository = userRepository;
            _xignite = xignite;
            this.securityEnumTranslator = securityEnumTranslator;
            this.blackoutTrxTranslator = blackoutTrxTranslator;
            this.featureRepository = featureRepository;
            this.companyRepository = companyRepository;
            this.documentManagementRepository = documentManagementRepository;
        }

        [Transaction]
        public int SecuritiesWithoutDefaultMarketPrices(int companyId)
        {
            var securities =
                context.BS__EMS_SECURITIES
                    .Count(x => x.COMPANYID == companyId && x.DEFAULTMARKETPRICECOLUMN == null);
            return securities;
        }

        [Transaction]
        public List<Security> GetSecurityList(int companyId)
        {
            var securities = QuerySecurities(companyId, null);
            return securities;
        }

        [Transaction]
        public List<Security> GetProposedSecurityList(int companyId, int userId)
        {
            return QueryProposedSecurities(companyId, null);
        }

        [Transaction]
        public Security GetSecurity(int securityId, int companyId)
        {
            var security = QuerySecurities(companyId, securityId).FirstOrDefault();
            return security;
        }

        [Transaction]
        public Security GetProposedSecurity(int securityId, int companyId, int userId)
        {
            return QueryProposedSecurities(companyId, securityId).FirstOrDefault();
        }

        [Transaction]
        public ISaveResult SaveSecurity(Security security, int userId, int roleId, int equityHolderId)
        {
            string tickerName = null;
            string marketName = null;
            ISaveResult result;
            int employeeRepId;
            int companyRepId;
            switch (roleId)
            {
                case 2:
                    employeeRepId = equityHolderId;
                    companyRepId = security.CompanyId;
                    break;
                case 4:
                    employeeRepId = userId;
                    companyRepId = 0;
                    break;
                case 22:
                    employeeRepId = userId;
                    companyRepId = 0;
                    break;
                default:
                    employeeRepId = 0;
                    companyRepId = 0;
                    break;
            }

            if (!string.IsNullOrEmpty(security.TickerSymbol) && !_xignite.IsTickerSymbolValid(security.TickerSymbol, security.StockExchange.XIExchangeId, ref tickerName, ref marketName))
            {
                result = new SaveResult();
                result.Errors.Add("Ticker symbol is not valid.");
                return result;
            }

            if (!string.IsNullOrEmpty(security.ISIN) && string.IsNullOrEmpty(security.TickerSymbol))
            {
                result = new SaveResult();
                result.Errors.Add("Ticker symbol is required when ISIN is present.");
                return result;
            }

            if (!string.IsNullOrEmpty(security.ISIN) && !_xignite.IsISINValid(security.ISIN, security.StockExchange.XIExchangeId, ref tickerName, ref marketName))
            {
                result = new SaveResult();
                result.Errors.Add("ISIN is not valid.");
                return result;
            }

            if (!string.IsNullOrEmpty(security.TickerSymbol) && !string.IsNullOrEmpty(security.ISIN) && !_xignite.IsTickerISINComboValid(security.TickerSymbol, security.ISIN, security.StockExchange.XIExchangeId, ref tickerName, ref marketName))
            {
                result = new SaveResult();
                result.Errors.Add("Ticker symbol and ISIN do not identify the same security.");
                return result;
            }

            if (this.featureRepository.IsFeatureEnabled(FeatureCode.EnableForeignExchangeRate, security.CompanyId).Enabled
                && companyRepository.IsMulticurrencyEnabled(security.CompanyId)
                && string.IsNullOrWhiteSpace(security.StockExchangeCurrency))
            {
                result = new SaveResult();
                result.Errors.Add("Currency is required when Multicurrency is enabled.");
                return result;
            }

            if (this.featureRepository.IsFeatureEnabled(FeatureCode.EnableForeignExchangeRate, security.CompanyId).Enabled
                && companyRepository.IsMulticurrencyEnabled(security.CompanyId)
                && !companyRepository.IsCompanyCurrency(security.CompanyId, security.StockExchangeCurrency))
            {
                result = new SaveResult();
                result.Errors.Add("Currency is not in the list of company currency.");
                return result;
            }

            if (security.IsProposed)
            {
                if (!companyRepository.IsCapTableAnalyticsEnabled(security.CompanyId) || !userRepository.IsCapTableAnalyticsEnabled(userId))
                {
                    result = new SaveResult();
                    result.Errors.Add("You cannot create Proposed Securities.");
                    return result;
                }

                bool createNew = !context.EMS_PROPOSED_SECURITIES.Any(x => x.SECURITYID == security.Id);
                result = PersistProposedSecurity(security, userId, roleId, employeeRepId, companyRepId, createNew);
            }
            else
            {
                bool createNew = !context.BS__EMS_SECURITIES.Any(x => x.SECURITYID == security.Id);
                result = PersistSecurity(security, userId, roleId, employeeRepId, companyRepId, createNew);
            }

            return result;
        }

        [Transaction]
        public ISaveResult DeleteSecurity(int securityId, int companyId)
        {
            var result = new SaveResult();
            var entity = context.BS__EMS_SECURITIES.FirstOrDefault(x => x.SECURITYID == securityId && x.COMPANYID == companyId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the security to delete.");
                return result;
            }

            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    context.BS__EMS_SECURITIES.Remove(entity);
                    result.RecordsChanged += context.SaveChanges();

                    // delete document package security links
                    var deleteResult = documentManagementRepository
                        .DeleteDocumentPackageRecipientLinks(RecipientLinkType.Security, securityId, companyId);
                    result.RecordsChanged += deleteResult;
                    Log.Information("Automatically deleted {deleteResult} document package link(s) to Security ID: {securityId} for Company ID: {companyId}",
                        deleteResult, securityId, companyId);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting the security");
                    result.Errors.Add("Error deleting the security");
                    transaction.Rollback();
                    return result;
                }

                transaction.Commit();
            }

            return result;
        }

        [Transaction]
        public ISaveResult DeleteProposedSecurity(int securityId, int companyId, int userId)
        {
            var result = new SaveResult();
            var entity = context.EMS_PROPOSED_SECURITIES.FirstOrDefault(x => x.SECURITYID == securityId && x.COMPANYID == companyId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the security to delete.");
                return result;
            }
            try
            {
                context.EMS_PROPOSED_SECURITIES.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting the proposed security");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error deleting the proposed security");
                return errResult;
            }
            return result;
        }

        [Transaction]
        public IConvertSeriesResult ConvertProposedSecurity(int securityId, int companyId, int userId, int roleId, int equityHoderId)
        {
            var result = new ConvertSeriesResult(securityId);
            var security = GetProposedSecurity(securityId, companyId, userId);

            if (security == null)
            {
                result.Errors.Add("Proposed security not found");
                return result;
            }

            security.Id = 0;
            security.CompanyId = companyId;
            security.IsProposed = false;

            var saveResult = SaveSecurity(security, userId, roleId, equityHoderId);
            result.Add(saveResult);

            if (!saveResult.Successful)
            {
                result.Errors.Add("Error converting proposed security.");
                return result;
            }

            var deleteResult = DeleteProposedSecurity(securityId, companyId, userId);
            result.Add(deleteResult);

            if (!deleteResult.Successful)
            {
                result.Warnings.Add("Production security has been created, but an error occurred while deleting the proposed security. Please, try to delete it manually or contact customer support.");
            }

            return result;
        }

        [Trace]
        private Expression<Func<BS__EMS_SECURITY_MARKET_PRICE, bool>> BuildFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_MARKET_PRICE>();

            if (filters.ContainsKey("pricedate") && filters["pricedate"].Count == 2)
            {
                var startDate = filters["pricedate"][0].ToDateTime();
                var endDate = filters["pricedate"][1].ToDateTime();

                predicate = predicate.And(x => x.PRICEDATE >= startDate && x.PRICEDATE <= endDate);
            }
            if (filters.ContainsKey("highprice") && filters["highprice"].Count > 0)
            {
                decimal price;
                if (decimal.TryParse(filters["highprice"].FirstOrDefault(), out price))
                    predicate = predicate.And(x => x.HIGHPRICE == price);

            }
            if (filters.ContainsKey("lowprice") && filters["lowprice"].Count > 0)
            {
                decimal price;
                if (decimal.TryParse(filters["lowprice"].FirstOrDefault(), out price))
                    predicate = predicate.And(x => x.LOWPRICE == price);
            }
            //HOW SHOULD THIS WORK?
            if (filters.ContainsKey("averageprice") && filters["averageprice"].Count > 0)
            {
                decimal price;
                if (decimal.TryParse(filters["averageprice"].FirstOrDefault(), out price))
                    predicate = predicate.And(x => x.HIGHPRICE == price);

            }
            if (filters.ContainsKey("closeprice") && filters["closeprice"].Count > 0)
            {
                decimal price;
                if (decimal.TryParse(filters["closeprice"].FirstOrDefault(), out price))
                    predicate = predicate.And(x => x.CLOSEPRICE == price);
            }
            if (filters.ContainsKey("defaultprice") && filters["defaultprice"].Count > 0)
            {
                decimal price;
                if (decimal.TryParse(filters["defaultprice"].FirstOrDefault(), out price))
                    predicate = predicate.And(x => x.MARKETPRICE == price);
            }
            return predicate;
        }

        [Transaction]
        public int CountMarketPrices(int securityId, int sessionVarsCompanyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_MARKET_PRICE>();
            predicate = predicate.And(x => x.SECURITYID == securityId);
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.BS__EMS_SECURITY_MARKET_PRICES.AsExpandable().Where(predicate).Count();
            return count;

        }

        [Transaction]
        public List<MarketPrice> GetMarketPrices(int securityId, int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "PriceDate", bool sortDescending = false)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITY_MARKET_PRICE>();
            predicate = predicate.And(x => x.SECURITYID == securityId).And(x => x.BS__EMS_SECURITIES.BS__EMS_COMPANY.COMPANYID == companyId);
            if (filters != null)
            {
                var filterPredicate = BuildFilterPredicate(filters);
                predicate = predicate.And(filterPredicate);
            }

            var entities = context.BS__EMS_SECURITY_MARKET_PRICES.AsExpandable().Where(predicate)
                .Select(x => new
                {
                    PriceDate = x.PRICEDATE,
                    DefaultPrice = x.MARKETPRICE,
                    HighPrice = x.HIGHPRICE,
                    LowPrice = x.LOWPRICE,
                    ClosePrice = x.CLOSEPRICE,
                    SpecialPrice = x.SPECIALPRICE

                }).Sort(GetPriceSort(sortColumn), sortDescending);

            var materialized = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();
            var prices = new List<MarketPrice>();
            foreach (var entity in materialized)
            {
                var price = new MarketPrice();
                price.PriceDate = entity.PriceDate;
                price.DefaultPrice = entity.DefaultPrice ?? 0;
                price.HighPrice = entity.HighPrice ?? 0;
                price.LowPrice = entity.LowPrice ?? 0;
                price.ClosePrice = entity.ClosePrice ?? 0;
                price.SpecialPrice = entity.SpecialPrice ?? 0;
                prices.Add(price);
            }
            return prices;
        }

        [Trace]
        private string GetPriceSort(string sortCol)
        {
            if (sortCol == "highPrice") return "HighPrice";
            if (sortCol == "lowPrice") return "LowPrice";
            if (sortCol == "closePrice") return "ClosePrice";
            if (sortCol == "defaultPrice") return "DefaultPrice";
            return "PriceDate";
        }

        [Transaction]
        public MarketPrice GetMarketPrice(int securityId, int companyId, DateTime asOfDate)
        {
            var entity =
                context.BS__EMS_SECURITY_MARKET_PRICES.Where(
                    x =>
                        x.SECURITYID == securityId && x.BS__EMS_SECURITIES.COMPANYID == companyId &&
                        DbFunctions.TruncateTime(x.PRICEDATE) == DbFunctions.TruncateTime(asOfDate))
                    .Select(x => new
                    {
                        PriceDate = x.PRICEDATE,
                        DefaultPrice = x.MARKETPRICE,
                        HighPrice = x.HIGHPRICE,
                        LowPrice = x.LOWPRICE,
                        ClosePrice = x.CLOSEPRICE,
                        SpecialPrice = x.SPECIALPRICE

                    }).FirstOrDefault();
            var price = new MarketPrice();
            if (entity != null)
            {
                price.PriceDate = entity.PriceDate;
                price.DefaultPrice = entity.DefaultPrice ?? 0;
                price.HighPrice = entity.HighPrice ?? 0;
                price.LowPrice = entity.LowPrice ?? 0;
                price.ClosePrice = entity.ClosePrice ?? 0;
                price.SpecialPrice = entity.SpecialPrice ?? 0;
            }
            return price;
        }

        [Transaction]
        public decimal GetMarketPrice(DateTime asOfDate, int stockOptionPlanId, string priceType)
        {
            decimal marketPrice = 0;
            var priceTransactionType = securityEnumTranslator.TranslateMarketPriceTransactionType(priceType);
            var marketPriceTransType = securityEnumTranslator.TranslateMarketPriceTransactionType(priceTransactionType);
            var parameters = new[]
            {
                new OracleParameter("InAsofDate", OracleDbType.Date).Value = asOfDate.Date,
                new OracleParameter("InStockOptionPlanId", OracleDbType.Decimal).Value = stockOptionPlanId,
                new OracleParameter("InFMVType", OracleDbType.Varchar2).Value = marketPriceTransType,
                new OracleParameter("Inforespp", OracleDbType.Decimal).Value = 0
            };

            try
            {
                marketPrice =
                    context.Database.SqlQuery<decimal>(
                        "select pkg_ems_securities.f_get_market_price(InAsofDate => :InAsofDate, InStockOptionPlanId => :InStockOptionPlanId, " +
                        " InFMVType => :InFMVType, Inforespp => :Inforespp)FROM DUAL", parameters).FirstOrDefault();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error Getting Market Price");
            }
            return marketPrice;
        }

        [Transaction]
        public decimal GetMarketPriceForESPP(DateTime asOfDate, int esppPlanId, string priceType)
        {
            decimal marketPrice = 0;
            var priceTransactionType = securityEnumTranslator.TranslateMarketPriceTransactionType(priceType);
            var marketPriceTransType = securityEnumTranslator.TranslateMarketPriceTransactionType(priceTransactionType);
            var parameters = new[]
            {
                new OracleParameter("InAsofDate", OracleDbType.Date).Value = asOfDate.Date,
                new OracleParameter("InStockOptionPlanId", OracleDbType.Decimal).Value = esppPlanId,
                new OracleParameter("InFMVType", OracleDbType.Varchar2).Value = marketPriceTransType,
                new OracleParameter("Inforespp", OracleDbType.Decimal).Value = 1
            };

            try
            {
                marketPrice =
                    context.Database.SqlQuery<decimal>(
                        "select pkg_ems_securities.f_get_market_price(InAsofDate => :InAsofDate, InStockOptionPlanId => :InStockOptionPlanId, " +
                        " InFMVType => :InFMVType, Inforespp => :Inforespp)FROM DUAL", parameters).FirstOrDefault();

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error Getting Market Price");
            }
            return marketPrice;
        }

        #region Get Security Helper methods
        [Transaction]
        public List<BlackoutPeriod> GetBlackoutPeriods(int securityId)
        {
            var entities = context.EMS_BLACKOUT_PERIODS.Where(x => x.SECURITYID == securityId).Select(x => new
            {
                blackoutPeriodId = x.BLACKOUTPERIODID,
                blackoutPeriodName = x.BLACKOUTPERIODNAME,
                IgnoreTerminationNonSection16Insiders = x.IGNORENONSECT16EXEMPS,
                beginDate = x.BEGINDATE,
                endDate = x.ENDDATE
            });
            var periods = new List<BlackoutPeriod>();
            foreach (var entity in entities)
            {
                var period = new BlackoutPeriod();
                period.Id = entity.blackoutPeriodId.ToInt();
                period.Name = entity.blackoutPeriodName;
                period.BlackoutStart = entity.beginDate;
                period.BlackoutEnd = entity.endDate;
                period.IgnoreTerminationNonSection16Insiders =
                    entity.IgnoreTerminationNonSection16Insiders?.ToUpper() == "Y";
                period.BlackoutAssignment = GetBlackoutAssignment(entity.blackoutPeriodId.ToInt());
                periods.Add(period);
            }
            return periods;
        }

        [Transaction]
        public BlackoutPeriod GetBlackoutPeriodDetails(int securityId, int periodId)
        {
            var entity = context.EMS_BLACKOUT_PERIODS
                .Where(x =>
                    x.SECURITYID == securityId &&
                    x.BLACKOUTPERIODID == periodId)
                .Select(x => new
                {
                    companyId = x.BS__EMS_SECURITIES.COMPANYID,
                    period = x
                })
                .FirstOrDefault();

            var period = new BlackoutPeriod();
            period.Id = entity.period.BLACKOUTPERIODID.ToInt();
            period.Name = entity.period.BLACKOUTPERIODNAME;
            period.BlackoutStart = entity.period.BEGINDATE;
            period.BlackoutEnd = entity.period.ENDDATE;
            period.IgnoreTerminationNonSection16Insiders = entity.period.IGNORENONSECT16EXEMPS?.ToUpper() == "Y";
            period.BlackoutAssignment = GetBlackoutAssignment(entity.period.BLACKOUTPERIODID.ToInt());
            period.BlackoutMethods = GetBlackoutMethods(entity.period.BLACKOUTPERIODID.ToInt(), entity.companyId.ToInt());
            period.ParticipantGroups = GetParticipantGroups(entity.period.BLACKOUTPERIODID.ToInt());

            return period;
        }

        [Trace]
        private void GetSecuritySchedules(Security security)
        {
            var schedules = security.IsProposed
                ? QueryProposedSecuritySchedules(security.Id)
                : QuerySecuritySchedules(security.Id);

            security.LiquidationRightsSchedules = GetSecuritySchedules(schedules, SecurtiyScheduleType.Liquidation);
            security.RedemptionRightsSchedules = GetSecuritySchedules(schedules, SecurtiyScheduleType.Redemption);
            security.DividendRightsSchedules = GetSecuritySchedules(schedules, SecurtiyScheduleType.Dividend);
        }

        [Trace]
        private List<SecuritySchedule> QuerySecuritySchedules(int securityId)
        {
            var entities = context.BS__EMS_SECURITIES
                .Single(x => x.SECURITYID == securityId).BS__EMS_SECURITY_SCHEDULE;

            var schedules = entities.Select(x => new SecuritySchedule()
            {
                ExpirationDate = x.EXPIRATIONDATE,
                ScheduleType = securityEnumTranslator.TranslateSecurityScheduleType(x.SCHEDULETYPE),
                StartDate = x.STARTDATE,
                Value = x.VALUE
            }).ToList();

            return schedules;
        }

        [Trace]
        private List<SecuritySchedule> QueryProposedSecuritySchedules(int proposedSecurityId)
        {
            var entities = context.EMS_PROPOSED_SECURITIES
                .Single(x => x.SECURITYID == proposedSecurityId).EMS_PROPOSED_SECURITY_SCHEDULE;

            var schedules = entities.Select(x => new SecuritySchedule()
            {
                ExpirationDate = x.EXPIRATIONDATE,
                ScheduleType = securityEnumTranslator.TranslateSecurityScheduleType(x.SCHEDULETYPE),
                StartDate = x.STARTDATE,
                Value = x.VALUE
            }).ToList();

            return schedules;
        }

        [Trace]
        private IList<SecuritySchedule> GetSecuritySchedules(IEnumerable<SecuritySchedule> schedules, SecurtiyScheduleType securtiyScheduleType)
        {
            return schedules
                .Where(x => x.ScheduleType == securtiyScheduleType)
                .OrderBy(x => x.StartDate)
                .ToList();
        }

        [Transaction]
        public List<StockSplit> GetStockSplits(int securityId)
        {
            var stockSplitsList = new List<StockSplit>();
            var translator = new PlanEnumTranslator();
            var entities = context.BS__EMS_SECURITY_SPLITS.Where(x => x.SECURITYID == securityId).Select(x => new
            {
                securitySplitId = x.SECURITYSPLITID,
                recordDate = x.RECORDDATE,
                splitDate = x.SPLITDATE,
                numerator = x.NUMERATOR,
                denominator = x.DENOMINATOR,
                postSplitShares = x.POSTSPLITSHARES,
                preSplitShares = x.PRESPLITSHARES,
                clientSignOff = x.CLIENTSIGNOFF,
                processingBeginDate = x.PROCESSINGBEGINDATE,
                processingEndDate = x.PROCESSINGENDDATE,
                ApprovalDate = x.SOAAPPROVALDATETIME,
                ApprovalUserId = x.SOAAPPROVALUSERID,
                PayableDate = x.PAYABLEDATE,
                DeclarationDate = x.DECLARATIONDATE,
                ExDate = x.EXDATE,
                PriceRoundingPrecision = x.PRICEROUNDINGPRECISION,
                FractionalShareRounding = x.SHAREROUNDING,
                StockPriceRounding = x.PRICEROUNDING
            }).ToList();

            foreach (var entity in entities)
            {
                var split = new StockSplit
                {
                    Id = entity.securitySplitId.ToInt(),
                    SplitRecordDate = entity.recordDate ?? entity.splitDate,
                    Numerator = entity.recordDate == null ? entity.numerator : entity.postSplitShares,
                    Denominator = entity.recordDate == null ? entity.denominator : entity.preSplitShares,
                    ConversionFactorPreSplit = entity.preSplitShares,
                    ConversionFactorPostSplit = entity.postSplitShares,
                    ApprovedForProcessing = entity.clientSignOff == "Y",
                    ProcessingBeginDate = entity.processingBeginDate,
                    ProcessingEndDate = entity.processingEndDate,
                    SplitType = entity.postSplitShares > entity.preSplitShares ? SplitType.Forward : SplitType.Reverse,
                    PriceRoundingPrecision = entity.PriceRoundingPrecision.ToInt(),
                    StockPriceRounding = translator.TranslateRoundingRule(entity.StockPriceRounding),
                    FractionalShareRounding = translator.TranslateRoundingRule(entity.FractionalShareRounding)
                };
                if (entity.ExDate != null)
                {
                    split.ExDate = entity.ExDate.Value;
                }
                if (entity.DeclarationDate != null)
                {
                    split.DeclarationDate = entity.DeclarationDate.Value;
                }
                if (entity.PayableDate != null)
                {
                    split.PayableDate = entity.PayableDate.Value;
                }
                stockSplitsList.Add(split);
            }
            return stockSplitsList;
        }

        [Transaction]
        public List<AuthorizedShares> GetAuthorizedShares(int securityId)
        {
            var authorizedShares = new List<AuthorizedShares>();
            var entities = context.BS__EMS_SECURITIES_AUTH_SHARES.Where(x => x.SECURITYID == securityId).Select(x => new
            {
                securityId = x.SECURITYID,
                authorizationDate = x.AUTHORIZATIONDATE,
                sharesAuthorized = x.AUTHORIZEDSHARES,
                comments = x.COMMENTS
            }).ToList();

            foreach (var entity in entities)
            {
                var authShare = new AuthorizedShares();
                authShare.SecurityId = entity.securityId.ToInt();
                authShare.AuthorizationDate = entity.authorizationDate;
                authShare.Comment = entity.comments;
                authShare.Shares = entity.sharesAuthorized;
                authorizedShares.Add(authShare);
            }
            return authorizedShares;
        }

        [Transaction]
        public List<AuthorizedShares> GetAuthorizedSharesForProposedSecurity(int securityId)
        {
            var entities = context.EMS_PROPOSED_SECURITY_AUTH_SHARES.Where(x => x.PROPOSEDSECURITYID == securityId).Select(x => new
            {
                securityId = x.PROPOSEDSECURITYID,
                authorizationDate = x.AUTHORIZATIONDATE,
                sharesAuthorized = x.AUTHORIZEDSHARES,
                comments = x.COMMENTS
            }).ToList();

            var authorizedShares = entities.Select(entity => new AuthorizedShares
            {
                SecurityId = entity.securityId.ToInt(),
                AuthorizationDate = entity.authorizationDate,
                Comment = entity.comments,
                Shares = entity.sharesAuthorized
            }).ToList();

            return authorizedShares;
        }

        [Trace]
        private BlackoutAssignment GetBlackoutAssignment(int blackoutPeriodId)
        {
            var assignment = new BlackoutAssignment();
            var entity = context.EMS_BLACKOUT_PERIODS.FirstOrDefault(x => x.BLACKOUTPERIODID == blackoutPeriodId);
            if (entity != null)
            {

                assignment.NamedExecutives = entity.NAMEDEXECUTIVES?.ToUpper() == "Y";
                assignment.AllEquityHolders = entity.ALLEQUITYHOLDERS?.ToUpper() == "Y";
                assignment.Officers = entity.OFFICERS?.ToUpper() == "Y";
                assignment.Insiders = entity.INSIDERS?.ToUpper() == "Y";
                assignment.Section16Insiders = entity.SECTION16INSIDERS?.ToUpper() == "Y";
                assignment.Directors = entity.DIRECTORS?.ToUpper() == "Y";
                assignment.TenPercentShareholders = entity.TENPERCENTSHAREHOLDERS?.ToUpper() == "Y";
            }
            return assignment;
        }

        [Trace]
        private List<BlackoutTransactionType> GetBlackoutMethods(int blackoutPeriodId, int companyId)
        {
            var methods = new List<BlackoutTransactionType>();
            bool lsEnabled = featureRepository.IsFeatureEnabled(FeatureCode.LongShares, companyId).Enabled;

            var blkPeriodElections =
                context.EMS_BLACKOUT_PERIOD_ELECTIONS
                .Where(x => x.BLACKOUTPERIODID == blackoutPeriodId)
                .Select(x => x.ELECTION)
                .ToArray();

            foreach (var election in blkPeriodElections)
            {
                var method = blackoutTrxTranslator.TranslateTransactionType(election);
                if (lsEnabled || method != BlackoutTransactionType.LongShares)
                {
                    methods.Add(method);
                }
            }

            return methods;
        }

        [Trace]
        private List<ParticipantGroup> GetParticipantGroups(int blackoutPeriodId)
        {
            var participantGroup = new List<ParticipantGroup>();
            // Departments
            participantGroup.AddRange(GetSingleParticipantGroup(blackoutPeriodId, LookupCategory.Department));
            // Titles
            participantGroup.AddRange(GetSingleParticipantGroup(blackoutPeriodId, LookupCategory.JobTitle));
            // Branch
            participantGroup.AddRange(GetSingleParticipantGroup(blackoutPeriodId, LookupCategory.Branch));
            // Section
            participantGroup.AddRange(GetSingleParticipantGroup(blackoutPeriodId, LookupCategory.Section));
            // Experience Group
            participantGroup.AddRange(GetSingleParticipantGroup(blackoutPeriodId, LookupCategory.ExperienceGroup));
            return participantGroup;
        }

        [Trace]
        private List<ParticipantGroup> GetSingleParticipantGroup(int blackoutPeriodId, LookupCategory category)
        {
            var participantGroup = new List<ParticipantGroup>();
            var entities =
                context.EMS_BLACKOUT_PERIOD_CATEGORIES.Where(
                    x => x.BLACKOUTPERIODID == blackoutPeriodId && x.BS__LOOKUP_VALUE.LOOKUPCATEGORYID == (int)category).ToList();
            foreach (var entity in entities)
            {
                var group = new ParticipantGroup();
                group.GroupName = entity.BS__LOOKUP_VALUE.VALUE;
                group.LookUpId = entity.LOOKUPID.ToInt();
                participantGroup.Add(group);
            }
            return participantGroup;
        }
        #endregion

        [Transaction]
        public SecurityOptions GetSecurityOptions(int companyId)
        {
            var securityOptions = new SecurityOptions();
            securityOptions.ConversionSecurities = GetConversionSecurities(companyId);
            securityOptions.SecurityTypes = GetSecurityTypes();
            securityOptions.StockExchanges = GetExchanges(companyId);
            securityOptions.Departments = GetLookupTableOptions(companyId, LookupCategory.Department);
            securityOptions.Titles = GetLookupTableOptions(companyId, LookupCategory.JobTitle);
            securityOptions.Branches = GetLookupTableOptions(companyId, LookupCategory.Branch);
            securityOptions.Sections = GetLookupTableOptions(companyId, LookupCategory.Section);
            securityOptions.ExperienceGroups = GetLookupTableOptions(companyId, LookupCategory.ExperienceGroup);
            return securityOptions;
        }

        [Transaction]
        public ISaveResult SaveMarketPrice(int companyId, MarketPrice marketPrice)
        {
            // THIS METHOD IS NOT RESPONSIBLE FOR PERSISTING MARKET PRICES WHEN WE'RE CREATING A NEW SECURITY.
            // We only handle prices for existing securities here because we can have thousands of prices and we don't want to update all of them.
            // Handling of prices under a new security is handled by the private function 'SaveMarketPrices'
            var result = new SaveResult();
            var entity =
                context.BS__EMS_SECURITY_MARKET_PRICES.FirstOrDefault(
                    x =>
                        x.SECURITYID == marketPrice.SecurityId && x.PRICEDATE == marketPrice.PriceDate.Date &&
                        x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (entity == null)
            {
                entity = new BS__EMS_SECURITY_MARKET_PRICE
                {
                    SECURITYID = marketPrice.SecurityId,
                };
                context.BS__EMS_SECURITY_MARKET_PRICES.Add(entity);
            }
            entity.PRICEDATE = marketPrice.PriceDate.Date;
            if (entity.HIGHPRICE != marketPrice.HighPrice)
            {
                entity.HIGHPRICE = marketPrice.HighPrice;
                entity.ISHIGHPRICEMANUALLYUPDATED = "Y";
            }

            if (entity.LOWPRICE != marketPrice.LowPrice)
            {
                entity.LOWPRICE = marketPrice.LowPrice;
                entity.ISLOWPRICEMANUALLYUPDATED = "Y";
            }

            if (entity.CLOSEPRICE != marketPrice.ClosePrice)
            {
                entity.CLOSEPRICE = marketPrice.ClosePrice;
                entity.ISCLOSEPRICEMANUALLYUPDATED = "Y";
            }

            entity.SPECIALPRICE = marketPrice.SpecialPrice;
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while writing market price to database.");
                result.Errors.Add("Error while trying to save Market Price");
                return result;
            }
            return result;
        }

        [Transaction]
        public ISaveResult DeleteMarketPrice(int companyId, int securityId, DateTime priceDate)
        {
            var result = new SaveResult();
            var entity =
                context.BS__EMS_SECURITY_MARKET_PRICES.FirstOrDefault(
                    x =>
                        x.SECURITYID == securityId && x.PRICEDATE == priceDate.Date &&
                        x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the Market Price to delete");
                return result;
            }
            try
            {
                context.BS__EMS_SECURITY_MARKET_PRICES.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error while trying to delete market price");
                result.Errors.Add("Error trying to delete Market Price");
                return result;
            }
            return result;
        }

        #region Get Options Helper Methods
        [Trace]
        private Dictionary<string, string> GetSecurityTypes()
        {
            var securityTypes = new Dictionary<string, string>();
            var entities = context.BS__LOOKUP_VALUES.Where(x => x.LOOKUPCATEGORYID == (int)LookupCategory.SecurityType);

            foreach (var entity in entities)
            {
                securityTypes.Add(entity.VALUE, entity.VALUE);
            }
            return securityTypes;
        }

        [Trace]
        private Dictionary<int, string> GetConversionSecurities(int companyId)
        {
            var conversionSecurities = new Dictionary<int, string>();

            var entities = context.BS__EMS_SECURITIES.Where(x => x.COMPANYID == companyId);

            foreach (var entity in entities.ToList())
            {
                var securityName = entity.SECURITYNAME ?? entity.TICKERSYMBOL;
                if (!string.IsNullOrEmpty(entity.SERIES))
                {
                    securityName = securityName + " - " + entity.SERIES;
                }
                conversionSecurities.Add(entity.SECURITYID.ToInt(), securityName);
            }
            return conversionSecurities;
        }

        [Trace]
        private Dictionary<string, string> GetExchanges(int companyId)
        {
            var exchanges = new Dictionary<string, string>();
            var exchangeEntitiesInner =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 16)
                    .Select(x => x.VALUE)
                    .Concat(context.BS__EMS_SECURITIES.Where(y => y.COMPANYID == companyId).Select(y => y.XIEXCHANGEID)).ToList();
            var exchangeEntities = context.EMS_STOCK_EXCHANGES.Where(x => exchangeEntitiesInner.Contains(x.XIEXCHANGEID)).Select(x => new
            {
                id = x.XIEXCHANGEID,
                value = x.NAME
            });
            foreach (var entity in exchangeEntities.ToList())
            {
                exchanges.Add(entity.id, entity.value);
            }
            return exchanges;
        }

        [Trace]
        private Dictionary<int, string> GetLookupTableOptions(int companyId, LookupCategory category)
        {
            var options = new Dictionary<int, string>();
            var categoryId = (int)category;
            var entities =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == categoryId);
            foreach (var entity in entities.ToList())
            {
                options.Add(entity.LOOKUPID.ToInt(), entity.VALUE);
            }
            return options;
        }
        #endregion


        #region Query Securities
        [Trace]
        private List<Security> QuerySecurities(int companyId, int? securityId)
        {
            var predicate = PredicateBuilder.True<BS__EMS_SECURITIES>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (securityId.HasValue) predicate = predicate.And(x => x.SECURITYID == securityId.Value);

            // Oracle 11 does not support cross apply and does not allow doing calculations in select statement.
            // Therefore a second predicate is needed as workaround, please refer to NegativeTreasureShares and PositiveTreasureShares.
            var predicateForShares = PredicateBuilder.True<BS__EMS_SECURITY_ISSUE>();
            predicateForShares = predicateForShares.And(x => x.COMPANYID == companyId);
            if (securityId.HasValue) predicateForShares = predicateForShares.And(x => x.SECURITYID == securityId.Value);

            var issueTypeCodes = new[] { "S", "N" };
            var entities = context.BS__EMS_SECURITIES.AsExpandable().Where(predicate).Select(x => new
            {
                SecurityId = x.SECURITYID,
                SecurityName = x.SECURITYNAME,
                Series = x.SERIES,
                TickerSymbol = x.TICKERSYMBOL,
                NextCertificateNumber = x.NEXTCERTIFICATENUMBER,
                DateCreated = x.DATECREATED,
                OriginalPrice = x.ORIGINALPRICE,
                CertificatePrefix = x.CERTIFICATEPREFIX,
                VotingRights = x.VOTINGRIGHTS == "Y",
                ClientSecurityId = x.CLIENTSECURITYID,
                IncludeInBrokerInterface = x.INCLUDEINBROKERINTERFACE == "Y",
                ISIN = x.ISIN,
                ConversionPrice = x.CONVERSIONPRICE,
                ConversionShares = x.CONVERSIONRATIO,
                ConversionSecurityId = x.CONVERSIONSECURITYID,
                ModelingConversionPrice = x.CONVERSIONPRICE > 0 ? x.CONVERSIONPRICE : 1,
                ExtraConvCost = x.ADDITIONALCONVERSIONCOST,
                ParValue = x.PARVALUE,
                PrincipalSum = x.PRINCIPALSUM,
                InterestRate = x.INTERESTRATE,
                TermMonths = x.DEBTTERMMONTHS,
                GenerateStockLink = x.ISDISPGENCERT == "Y",
                XiExchangeId = x.XIEXCHANGEID,
                StockExchange = context.EMS_STOCK_EXCHANGES.Where(y => y.XIEXCHANGEID == x.XIEXCHANGEID).Select(y => y.NAME).FirstOrDefault(),
                SecurityType = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == 11 && y.LOOKUPID == x.SECURITYTYPELOOKUPID).Select(y => y.VALUE).FirstOrDefault(),
                GeneralBasis = x.DEFAULTMARKETPRICECOLUMN,
                SequenceNumber = x.SEQUENCENUM,
                CurrentDividendRate = OracleFunctions.F_EMS_DIVIDEND_RATE(x.SECURITYID, DateTime.Now) * 100,
                CurrentDividendAmount = OracleFunctions.F_EMS_DIVIDEND_PER_SHARE(x.SECURITYID, DateTime.Now),
                OutstandingShares = OracleFunctions.F_BS__EMS_GET_OUTSTND_SHARES(x.SECURITYID, DateTime.Now),
                CurrentAuthorizedShares = OracleFunctions.F_BS__EMS_GET_AUTHSHRS(x.SECURITYID, DateTime.Now),
                NegativeTreasureShares = (from si in context.BS__EMS_SECURITY_ISSUES.AsExpandable().Where(predicateForShares)
                                          where si.TREASURYSHARES != null
                                          && issueTypeCodes.Contains(si.ISSUETYPECODE) && si.CANCELLATIONREFERENCEID == null
                                          select si.TREASURYSHARES * (-1)).Sum(),
                PositiveTreasureShares = (from si in context.BS__EMS_SECURITY_ISSUES.AsExpandable().Where(predicateForShares)
                                          where si.TREASURYSHARES != null
                                          && si.ISSUETYPECODE == "P"
                                          select si.TREASURYSHARES).Sum(),
                IssueTypeCode = (from si in context.BS__EMS_SECURITY_ISSUES
                                 where si.SECURITYID == x.SECURITYID
                                 && (si.ISSUETYPECODE == "P" || issueTypeCodes.Contains(si.ISSUETYPECODE) && si.CANCELLATIONREFERENCEID == null)
                                 select si.ISSUETYPECODE).FirstOrDefault(),
                ClosedDate = x.CLOSEDDATE,
                DividendsPaidConvertible = x.DIVIDENDSPAIDCONVERTIBLE,
                DividendsPaidNonConvertible = x.DIVIDENDSPAIDNONCONVERTIBLE,
                Seniority = x.SENIORITY,
                DividendCompounding = x.DIVIDENDCOMPOUNDING == "Y",
                Participation = x.PARTICIPATION == "Y",
                DividendsAccrualFrequency = x.DIVIDENDCOMPOUNDINGFREQUENCY,
                LiquidationPrefMultiple = x.LIQUIDATIONPREFMULTIPLIER,
                DividendYield = x.DIVIDENDYIELD,
                ParticipationCapMultiple = x.PARTICIPATIONCAPMULTIPLE,
                PreMoneyValuation = x.PREMONEYVALUATION,
                PostMoneyValuation = x.POSTMONEYVALUATION,
                IsDefaultLongSharesSecurityId = x.SECURITYID == x.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED.DEFAULTLONGSHARESSECURITYID,
                VotingMultiple = x.VOTINGMULTIPLE,
                ParticipationCap = x.PARTICIPATIONCAP == "Y",
                ParticipationCapBasis = x.PARTICIPATIONCAPBASIS,
                ParticipationIncludeDividendsInCap = x.PARTICIPANTINCDIVINCAP == "Y",

                LiquidationPreference = x.LIQUIDATIONPREFERENCE == "Y",
                LiquidationRightsPreference = x.LIQUIDATIONPREFPREFERENCE,
                LiquidationPrefPricePerShare = x.LIQUIDATIONPREFPRICEPERSHARE,

                RedemptionRights = x.REDEMPTIONRIGHTS == "Y",
                RedemptionOriginalIssuePercent = x.REDEMPTIONORIGISSUEPCT,

                DividendRights = x.DIVIDENDRIGHTS == "Y",
                DividendPayout = x.DIVIDENDPAYOUT,
                DividendRate = x.DIVIDENDRATE,
                DividendAccrualDays = x.DIVIDENDACCURALDAYS,
                DividendsPaidIn = x.DIVIDENDSPAIDIN,
                DividendPaidUponLiquidation = x.DIVIDENDPAIDUPONLIQUIDATION == null ? (bool?)null : x.DIVIDENDPAIDUPONLIQUIDATION == "Y",
                DividendPaidUponConversion = x.DIVIDENDPAIDUPONCONVERSION == null ? (bool?)null : x.DIVIDENDPAIDUPONCONVERSION == "Y",
                DividendPaidUponRedemption = x.DIVIDENDPAIDUPONREDEMPTION == null ? (bool?)null : x.DIVIDENDPAIDUPONREDEMPTION == "Y",
                DividendPaymentPriceCalc = x.DIVIDENDPAYMENTPRICECALC,
                DividendFixedValuePerShare = x.DIVIDENDFIXEDVALUEPERSHARE,
                StockExchangeCurrency = x.STOCKEXCHANGECURRENCY
            }).OrderBy(x => x.SequenceNumber).ToList();

            var securities = new List<Security>();
            foreach (var entity in entities)
            {
                var security = new Security();

                security.TreasuryShares = entity.NegativeTreasureShares.ToDecimal() + entity.PositiveTreasureShares.ToDecimal();
                security.CurrentDividendRate = entity.CurrentDividendRate;
                security.CurrentDividendAmount = entity.CurrentDividendAmount;
                security.TotalOutstandingShares = entity.OutstandingShares;
                security.CurrentAuthorizedShares = entity.CurrentAuthorizedShares;

                security.Id = entity.SecurityId.ToInt();
                security.SecurityName = entity.SecurityName;
                security.SecurityType = string.IsNullOrEmpty(entity.SecurityType) ? (SecurityType?)null : securityEnumTranslator.TranslateSecurityType(entity.SecurityType);
                security.Series = entity.Series ?? "";
                security.TickerSymbol = entity.TickerSymbol ?? "";
                security.ISIN = entity.ISIN ?? "";
                security.StockExchange = new StockExchange
                {
                    XIExchangeId = entity.XiExchangeId,
                    Name = entity.StockExchange
                };
                security.NextCertificateNumber = entity.NextCertificateNumber.ToInt();
                security.DateCreated = entity.DateCreated ?? new DateTime();
                security.OriginalPrice = entity.OriginalPrice ?? 0;
                security.CertificatePrefix = entity.CertificatePrefix ?? "";
                security.VotingRights = entity.VotingRights;
                security.ClientSecurityId = entity.ClientSecurityId ?? "";
                security.IncludeInBrokerInterface = entity.IncludeInBrokerInterface;
                security.ConversionPrice = entity.ConversionPrice ?? 0;
                security.ConversionSecurityId = (int?)entity.ConversionSecurityId;
                security.ConversionShares = entity.ConversionShares ?? 0;
                security.AdditionalConversionCostPerShare = entity.ExtraConvCost ?? 0;
                security.ParValue = entity.ParValue ?? 0;
                security.PrinicipalSum = entity.PrincipalSum ?? 0;
                security.InterestRate = entity.InterestRate ?? 0;
                security.TermMonths = entity.TermMonths?.ToInt() ?? 0;
                security.GeneratedStockCertLink = entity.GenerateStockLink;
                security.DefaultLongShareSecurity = entity.IsDefaultLongSharesSecurityId;
                security.GeneralBasis = securityEnumTranslator.TranslateGeneralBasis(entity.GeneralBasis ?? "C");
                security.SequenceNumber = entity.SequenceNumber?.ToInt() ?? 0;
                security.ClosedDate = entity.ClosedDate;
                security.DividendsPaidConvertible = entity.DividendsPaidConvertible.ToDividendsPaidUponType();
                security.DividendsPaidNonConvertible = entity.DividendsPaidNonConvertible;
                security.Seniority = entity.Seniority.ToInt();
                security.DividendCompounding = entity.DividendCompounding;
                security.Participation = entity.Participation;
                security.DividendsAccrualFrequency = entity.DividendsAccrualFrequency.ToDividendsAccrualFrequencyType();
                security.LiquidationPrefMultiple = entity.LiquidationPrefMultiple;
                security.DividendYield = entity.DividendYield;
                security.ParticipationCapMultiple = entity.ParticipationCapMultiple;
                security.PreMoneyValuation = entity.PreMoneyValuation;
                security.PostMoneyValuation = entity.PostMoneyValuation;
                security.VotingMultiple = entity.VotingMultiple;
                security.ParticipationCap = entity.ParticipationCap;
                security.ParticipationCapBasis = securityEnumTranslator.TranslateParticipationCapBasis(entity.ParticipationCapBasis);
                security.ParticipationIncludeDividendsInCap = entity.ParticipationIncludeDividendsInCap;

                security.LiquidationPreference = entity.LiquidationPreference;
                security.LiquidationRightsPreference = securityEnumTranslator.TranslateLiquidationRightsPreference(entity.LiquidationRightsPreference);
                security.LiquidationPrefPricePerShare = entity.LiquidationPrefPricePerShare;

                security.RedemptionRights = entity.RedemptionRights;
                security.RedemptionOriginalIssuePercent = entity.RedemptionOriginalIssuePercent;

                security.DividendRights = entity.DividendRights;
                security.DividendPayout = securityEnumTranslator.TranslateDividendPayout(entity.DividendPayout);
                security.DividendRate = entity.DividendRate;
                security.DividendAccrualDays = entity.DividendAccrualDays.ToAccrualDaysType();
                security.DividendsPaidIn = securityEnumTranslator.TranslateDividendsPaidIn(entity.DividendsPaidIn);
                security.DividendPaidUponLiquidation = entity.DividendPaidUponLiquidation;
                security.DividendPaidUponConversion = entity.DividendPaidUponConversion;
                security.DividendPaidUponRedemption = entity.DividendPaidUponRedemption;
                security.DividendPaymentPriceCalc = securityEnumTranslator.TranslateDividendPaymentPriceCalculation(entity.DividendPaymentPriceCalc);
                security.DividendFixedValuePerShare = entity.DividendFixedValuePerShare;
                security.StockExchangeCurrency = entity.StockExchangeCurrency;
                // Get related values if we're getting the details of a single security
                if (securityId.HasValue)
                {
                    security.AuthorizedShares = GetAuthorizedShares(securityId.Value);
                    security.BlackoutPeriods = GetBlackoutPeriods(securityId.Value);
                    security.StockSplits = GetStockSplits(securityId.Value);

                    GetSecuritySchedules(security);
                }

                securities.Add(security);
            }

            return securities;
        }

        [Trace]
        private List<Security> QueryProposedSecurities(int companyId, int? securityId)
        {
            var predicate = PredicateBuilder.True<EMS_PROPOSED_SECURITIES>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (securityId.HasValue) predicate = predicate.And(x => x.SECURITYID == securityId.Value);

            var entities = context.EMS_PROPOSED_SECURITIES.AsExpandable().Where(predicate).Select(x => new
            {
                SecurityId = x.SECURITYID,
                SecurityName = x.SECURITYNAME,
                Series = x.SERIES,
                TickerSymbol = x.TICKERSYMBOL,
                NextCertificateNumber = x.NEXTCERTIFICATENUMBER,
                DateCreated = x.DATECREATED,
                OriginalPrice = x.ORIGINALPRICE,
                CertificatePrefix = x.CERTIFICATEPREFIX,
                VotingRights = x.VOTINGRIGHTS == "Y",
                ClientSecurityId = x.CLIENTSECURITYID,
                IncludeInBrokerInterface = x.INCLUDEINBROKERINTERFACE == "Y",
                ISIN = x.ISIN,
                ConversionPrice = x.CONVERSIONPRICE,
                ConversionShares = x.CONVERSIONRATIO,
                ConversionSecurityId = x.CONVERSIONSECURITYID,
                ExtraConvCost = x.ADDITIONALCONVERSIONCOST,
                ParValue = x.PARVALUE,
                PrincipalSum = x.PRINCIPALSUM,
                InterestRate = x.INTERESTRATE,
                TermMonths = x.DEBTTERMMONTHS,
                GenerateStockLink = x.ISDISPGENCERT == "Y",
                XiExchangeId = x.XIEXCHANGEID,
                StockExchange = context.EMS_STOCK_EXCHANGES.Where(y => y.XIEXCHANGEID == x.XIEXCHANGEID).Select(y => y.NAME).FirstOrDefault(),
                SecurityType = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == 11 && y.LOOKUPID == x.SECURITYTYPELOOKUPID).Select(y => y.VALUE).FirstOrDefault(),
                GeneralBasis = x.DEFAULTMARKETPRICECOLUMN,
                SequenceNumber = x.SEQUENCENUM,
                CurrentAuthorizedShares = x.EMS_PROPOSED_SECURITY_AUTH_SHARES
                    .Where(a => a.AUTHORIZATIONDATE < DateTime.Now)
                    .OrderByDescending(a => a.AUTHORIZATIONDATE)
                    .FirstOrDefault(),
                ClosedDate = x.CLOSEDDATE,
                DividendsPaidConvertible = x.DIVIDENDSPAIDCONVERTIBLE,
                DividendsPaidNonConvertible = x.DIVIDENDSPAIDNONCONVERTIBLE,
                Seniority = x.SENIORITY,
                DividendCompounding = x.DIVIDENDCOMPOUNDING == "Y",
                Participation = x.PARTICIPATION == "Y",
                DividendsAccrualFrequency = x.DIVIDENDCOMPOUNDINGFREQUENCY,
                LiquidationPrefMultiple = x.LIQUIDATIONPREFMULTIPLIER,
                DividendYield = x.DIVIDENDYIELD,
                ParticipationCapMultiple = x.PARTICIPATIONCAPMULTIPLE,
                PreMoneyValuation = x.PREMONEYVALUATION,
                PostMoneyValuation = x.POSTMONEYVALUATION,
                //IsDefaultLongSharesSecurityId = x.SECURITYID == x.BS__EMS_COMPANY.EMS_COMPANY_EXTENDED.DEFAULTLONGSHARESSECURITYID,
                VotingMultiple = x.VOTINGMULTIPLE,
                ParticipationCap = x.PARTICIPATIONCAP == "Y",
                ParticipationCapBasis = x.PARTICIPATIONCAPBASIS,
                ParticipationIncludeDividendsInCap = x.PARTICIPANTINCDIVINCAP == "Y",

                LiquidationPreference = x.LIQUIDATIONPREFERENCE == "Y",
                LiquidationRightsPreference = x.LIQUIDATIONPREFPREFERENCE,
                LiquidationPrefPricePerShare = x.LIQUIDATIONPREFPRICEPERSHARE,

                RedemptionRights = x.REDEMPTIONRIGHTS == "Y",
                RedemptionOriginalIssuePercent = x.REDEMPTIONORIGISSUEPCT,

                DividendRights = x.DIVIDENDRIGHTS == "Y",
                DividendPayout = x.DIVIDENDPAYOUT,
                DividendRate = x.DIVIDENDRATE,
                DividendAccuralDays = x.DIVIDENDACCURALDAYS,
                DividendsPaidIn = x.DIVIDENDSPAIDIN,
                DividendPaidUponLiquidation = x.DIVIDENDPAIDUPONLIQUIDATION,
                DividendPaidUponConversion = x.DIVIDENDPAIDUPONCONVERSION,
                DividendPaidUponRedemption = x.DIVIDENDPAIDUPONREDEMPTION,
                DividendPaymentPriceCalc = x.DIVIDENDPAYMENTPRICECALC,
                DividendFixedValuePerShare = x.DIVIDENDFIXEDVALUEPERSHARE,
            }).OrderBy(x => x.SequenceNumber).ToList();

            var securities = new List<Security>();
            foreach (var entity in entities)
            {
                var security = new Security
                {
                    // Proposed securities don't have dividends, so these are always zero
                    CurrentDividendRate = 0,
                    CurrentDividendAmount = 0,

                    // Proposed securities have no issuances, so TotalOutstandingShares is equal to CurrentAuthorizedShares
                    TotalOutstandingShares = entity.CurrentAuthorizedShares?.AUTHORIZEDSHARES ?? 0,
                    CurrentAuthorizedShares = entity.CurrentAuthorizedShares?.AUTHORIZEDSHARES ?? 0,

                    Id = entity.SecurityId.ToInt(),
                    SecurityName = entity.SecurityName,
                    SecurityType = string.IsNullOrEmpty(entity.SecurityType) ? (SecurityType?)null : securityEnumTranslator.TranslateSecurityType(entity.SecurityType),
                    Series = entity.Series ?? "",
                    TickerSymbol = entity.TickerSymbol ?? "",
                    ISIN = entity.ISIN ?? "",
                    StockExchange = new StockExchange
                    {
                        XIExchangeId = entity.XiExchangeId,
                        Name = entity.StockExchange
                    },
                    NextCertificateNumber = entity.NextCertificateNumber.ToInt(),
                    DateCreated = entity.DateCreated ?? new DateTime(),
                    OriginalPrice = entity.OriginalPrice ?? 0,
                    CertificatePrefix = entity.CertificatePrefix ?? "",
                    VotingRights = entity.VotingRights,
                    ClientSecurityId = entity.ClientSecurityId ?? "",
                    IncludeInBrokerInterface = entity.IncludeInBrokerInterface,
                    ConversionPrice = entity.ConversionPrice ?? 0,
                    ConversionSecurityId = (int?)entity.ConversionSecurityId,
                    ConversionShares = entity.ConversionShares ?? 0,
                    AdditionalConversionCostPerShare = entity.ExtraConvCost ?? 0,
                    ParValue = entity.ParValue ?? 0,
                    PrinicipalSum = entity.PrincipalSum ?? 0,
                    InterestRate = entity.InterestRate ?? 0,
                    TermMonths = entity.TermMonths?.ToInt() ?? 0,
                    GeneratedStockCertLink = entity.GenerateStockLink,
                    //security.DefaultLongShareSecurity = entity.IsDefaultLongSharesSecurityId;
                    GeneralBasis = securityEnumTranslator.TranslateGeneralBasis(entity.GeneralBasis ?? "C"),
                    SequenceNumber = entity.SequenceNumber?.ToInt() ?? 0,
                    ClosedDate = entity.ClosedDate,
                    DividendsPaidConvertible = entity.DividendsPaidConvertible.ToDividendsPaidUponType(),
                    DividendsPaidNonConvertible = entity.DividendsPaidNonConvertible,
                    Seniority = entity.Seniority.ToInt(),
                    DividendCompounding = entity.DividendCompounding,
                    Participation = entity.Participation,
                    DividendsAccrualFrequency = entity.DividendsAccrualFrequency.ToDividendsAccrualFrequencyType(),
                    LiquidationPrefMultiple = entity.LiquidationPrefMultiple,
                    DividendYield = entity.DividendYield,
                    ParticipationCapMultiple = entity.ParticipationCapMultiple,
                    PreMoneyValuation = entity.PreMoneyValuation,
                    PostMoneyValuation = entity.PostMoneyValuation,
                    VotingMultiple = entity.VotingMultiple,
                    ParticipationCap = entity.ParticipationCap,
                    ParticipationCapBasis = securityEnumTranslator.TranslateParticipationCapBasis(entity.ParticipationCapBasis),
                    ParticipationIncludeDividendsInCap = entity.ParticipationIncludeDividendsInCap,

                    LiquidationPreference = entity.LiquidationPreference,
                    LiquidationRightsPreference = securityEnumTranslator.TranslateLiquidationRightsPreference(entity.LiquidationRightsPreference),
                    LiquidationPrefPricePerShare = entity.LiquidationPrefPricePerShare,

                    RedemptionRights = entity.RedemptionRights,
                    RedemptionOriginalIssuePercent = entity.RedemptionOriginalIssuePercent,

                    DividendRights = entity.DividendRights,
                    DividendPayout = securityEnumTranslator.TranslateDividendPayout(entity.DividendPayout),
                    DividendRate = entity.DividendRate,
                    DividendAccrualDays = entity.DividendAccuralDays.ToAccrualDaysType(),
                    DividendsPaidIn = securityEnumTranslator.TranslateDividendsPaidIn(entity.DividendsPaidIn),
                    DividendPaidUponLiquidation = entity.DividendPaidUponLiquidation.ToNullableBoolean(),
                    DividendPaidUponConversion = entity.DividendPaidUponConversion.ToNullableBoolean(),
                    DividendPaidUponRedemption = entity.DividendPaidUponRedemption.ToNullableBoolean(),
                    DividendPaymentPriceCalc = securityEnumTranslator.TranslateDividendPaymentPriceCalculation(entity.DividendPaymentPriceCalc),
                    DividendFixedValuePerShare = entity.DividendFixedValuePerShare,

                    IsProposed = true
                };

                // Get related values if we're getting the details of a single security
                if (securityId.HasValue)
                {
                    security.AuthorizedShares = GetAuthorizedSharesForProposedSecurity(securityId.Value);
                    GetSecuritySchedules(security);
                }
                securities.Add(security);
            }

            return securities;
        }

        #endregion

        #region Save Security
        [Trace]
        private ISaveResult PersistSecurity(Security security, int userId, int roleId, int empSRepId, int companyFirmId, bool createNew)
        {
            var result = new SaveResult();
            BS__EMS_SECURITIES entity;
            using (var trans = context.Database.BeginTransaction())
            {
                if (createNew)
                {
                    entity = new BS__EMS_SECURITIES();
                    var key =
                        context.Database.SqlQuery<long>("SELECT SEQ_BS__EMS_SECURITIES.NextVal FROM DUAL")
                            .FirstOrDefault();
                    entity.SECURITYID = key;
                    entity.COMPANYID = security.CompanyId;
                    entity.DATECREATED = DateTime.Now.Date;
                    security.Id = key.ToInt();
                    result.CreatedIds.Add(key.ToInt());
                    context.BS__EMS_SECURITIES.Add(entity);
                }
                else
                {
                    entity =
                        context.BS__EMS_SECURITIES.FirstOrDefault(
                            x => x.SECURITYID == security.Id && x.COMPANYID == security.CompanyId);
                }

                if (entity != null)
                {
                    entity.SECURITYNAME = security.SecurityName;
                    entity.TICKERSYMBOL = security.TickerSymbol;
                    entity.ISIN = security.ISIN;
                    entity.XIEXCHANGEID = security.StockExchange.XIExchangeId;
                    entity.INCLUDEINBROKERINTERFACE = security.IncludeInBrokerInterface ? "Y" : "N";
                    entity.SECURITYTYPELOOKUPID = security.SecurityType.HasValue
                        ? (decimal?)securityEnumTranslator.TranslateSecurityType(security.SecurityType)
                        : null;
                    entity.SERIES = security.Series;
                    entity.CONVERSIONRATIO = security.ConversionShares;
                    entity.CONVERSIONPRICE = security.ConversionPrice;
                    entity.PARVALUE = security.ParValue;
                    entity.VOTINGRIGHTS = security.VotingRights ? "Y" : "N";
                    entity.CERTIFICATEPREFIX = security.CertificatePrefix;
                    entity.NEXTCERTIFICATENUMBER = security.NextCertificateNumber;
                    entity.ISDISPGENCERT = security.GeneratedStockCertLink ? "Y" : "N";
                    entity.ORIGINALPRICE = security.OriginalPrice;
                    entity.INTERESTRATE = security.InterestRate;
                    entity.CLIENTSECURITYID = security.ClientSecurityId;
                    entity.CONVERSIONSECURITYID = security.ConversionSecurityId;
                    entity.ADDITIONALCONVERSIONCOST = security.AdditionalConversionCostPerShare;
                    entity.PRINCIPALSUM = security.PrinicipalSum;
                    entity.DEBTTERMMONTHS = security.TermMonths;
                    entity.OUTSTANDINGPUBLICSHARES = 0;
                    entity.DEFAULTMARKETPRICECOLUMN = securityEnumTranslator.TranslateGeneralBasis(security.GeneralBasis);
                    entity.CLOSEDDATE = security.ClosedDate;
                    entity.SENIORITY = security.Seniority;
                    entity.LIQUIDATIONPREFMULTIPLIER = security.LiquidationPrefMultiple;
                    entity.PARTICIPATION = security.Participation ? "Y" : "N";
                    entity.PARTICIPATIONCAPMULTIPLE = security.ParticipationCapMultiple;
                    entity.PREMONEYVALUATION = security.PreMoneyValuation;
                    entity.POSTMONEYVALUATION = security.PostMoneyValuation;
                    entity.DIVIDENDSPAIDNONCONVERTIBLE = security.DividendsPaidNonConvertible;
                    entity.DIVIDENDCOMPOUNDING = security.DividendCompounding.ToDbString();
                    entity.DIVIDENDYIELD = security.DividendYield;
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODROLEID = roleId;
                    entity.LASTMODEMPSALESREPID = empSRepId;
                    entity.LASTMODCOMPANYFIRMID = companyFirmId;
                    entity.DATECREATED = security.DateCreated;
                    entity.VOTINGMULTIPLE = security.VotingMultiple;
                    entity.PARTICIPATIONCAP = security.ParticipationCap ? "Y" : "N";
                    entity.PARTICIPATIONCAPBASIS = securityEnumTranslator.TranslateParticipationCapBasis(security.ParticipationCapBasis);
                    entity.PARTICIPANTINCDIVINCAP = security.ParticipationIncludeDividendsInCap ? "Y" : "N";

                    entity.LIQUIDATIONPREFERENCE = security.LiquidationPreference ? "Y" : "N";
                    entity.LIQUIDATIONPREFPREFERENCE = securityEnumTranslator.TranslateLiquidationRightsPreference(security.LiquidationRightsPreference);
                    entity.LIQUIDATIONPREFPRICEPERSHARE = security.LiquidationPrefPricePerShare;

                    entity.REDEMPTIONRIGHTS = security.RedemptionRights ? "Y" : "N";
                    entity.REDEMPTIONORIGISSUEPCT = security.RedemptionOriginalIssuePercent;

                    entity.DIVIDENDRIGHTS = security.DividendRights ? "Y" : "N";
                    entity.DIVIDENDPAYOUT = securityEnumTranslator.TranslateDividendPayout(security.DividendPayout);
                    entity.DIVIDENDRATE = security.DividendRate;
                    entity.DIVIDENDACCURALDAYS = security.DividendAccrualDays.HasValue ? security.DividendAccrualDays.Value.ToDbString() : null;
                    entity.DIVIDENDSPAIDIN = securityEnumTranslator.TranslateDividendsPaidIn(security.DividendsPaidIn);
                    entity.DIVIDENDPAIDUPONLIQUIDATION = security.DividendPaidUponLiquidation.ToDbString();
                    entity.DIVIDENDPAIDUPONCONVERSION = security.DividendPaidUponConversion.ToDbString();
                    entity.DIVIDENDPAIDUPONREDEMPTION = security.DividendPaidUponRedemption.ToDbString();
                    entity.DIVIDENDPAYMENTPRICECALC = securityEnumTranslator.TranslateDividendPaymentPriceCalculation(security.DividendPaymentPriceCalc);
                    entity.DIVIDENDFIXEDVALUEPERSHARE = security.DividendFixedValuePerShare;

                    if (this.featureRepository.IsFeatureEnabled(FeatureCode.EnableForeignExchangeRate, security.CompanyId).Enabled)
                    {
                        entity.STOCKEXCHANGECURRENCY = security.StockExchangeCurrency;
                    }

                    SetSecurityDividendPropertyValues(security, entity);
                    SetSecuritySchedules(security, entity);

                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Security");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error while saving Security");
                    trans.Rollback();
                    return errResult;
                }

                try
                {
                    if (createNew)
                    {
                        SaveMarketPrices(security.MarketPrices, security.Id, userId, roleId, empSRepId, companyFirmId);
                        var errorResult = SaveStockSplits(security.StockSplits, security.Id, userId); // update stock splits
                        if (!errorResult.Successful)
                        {
                            result.Errors.Add(errorResult.Errors[0]);
                            trans.Rollback();
                            return errorResult;
                        }
                    }
                    SaveAuthorizedShares(security.AuthorizedShares, security.Id, userId, roleId, empSRepId, companyFirmId);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (DuplicateNameException ex)
                {
                    result.Errors.Add(ex.Message);
                    trans.Rollback();
                    return result;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error while saving security related records.");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error while saving security." + ex.Message);
                    trans.Rollback();
                    return errResult;
                }

                // update default ls security on the company if Long Shares feature is enabled
                result.RecordsChanged += companyRepository.UpdateCompanyDefaultLongShareSecurity(
                    entity.SECURITYID, security.DefaultLongShareSecurity);

                trans.Commit();
            }
            return result;
        }

        [Transaction]
        public ISaveResult PersistSecurityRights(Security security, int userId, int roleId, int empSRepId, int companyFirmId)
        {
            var result = new SaveResult();
            BS__EMS_SECURITIES entity;
            using (var trans = context.Database.BeginTransaction())
            {

                entity =
                    context.BS__EMS_SECURITIES.FirstOrDefault(
                        x => x.SECURITYID == security.Id && x.COMPANYID == security.CompanyId);

                if (entity != null)
                {
                    entity.CLOSEDDATE = security.ClosedDate;
                    entity.VOTINGRIGHTS = security.VotingRights ? "Y" : "N";
                    entity.VOTINGMULTIPLE = security.VotingMultiple;
                    entity.SENIORITY = security.Seniority;
                    entity.LIQUIDATIONPREFERENCE = security.LiquidationPreference ? "Y" : "N";
                    entity.LIQUIDATIONPREFPREFERENCE = securityEnumTranslator.TranslateLiquidationRightsPreference(security.LiquidationRightsPreference);
                    entity.LIQUIDATIONPREFPRICEPERSHARE = security.LiquidationPrefPricePerShare;
                    entity.REDEMPTIONRIGHTS = security.RedemptionRights ? "Y" : "N";
                    entity.REDEMPTIONORIGISSUEPCT = security.RedemptionOriginalIssuePercent;
                    entity.DIVIDENDRIGHTS = security.DividendRights ? "Y" : "N";
                    entity.DIVIDENDPAYOUT = securityEnumTranslator.TranslateDividendPayout(security.DividendPayout);
                    entity.DIVIDENDACCURALDAYS = security.DividendAccrualDays.HasValue ? security.DividendAccrualDays.Value.ToDbString() : null;
                    entity.DIVIDENDPAIDUPONLIQUIDATION = security.DividendPaidUponLiquidation.ToDbString();
                    entity.DIVIDENDPAIDUPONCONVERSION = security.DividendPaidUponConversion.ToDbString();
                    entity.DIVIDENDPAIDUPONREDEMPTION = security.DividendPaidUponRedemption.ToDbString();
                    entity.DIVIDENDRATE = security.DividendRate;
                    entity.DIVIDENDCOMPOUNDING = security.DividendCompounding.ToDbString();
                    entity.DIVIDENDSPAIDIN = securityEnumTranslator.TranslateDividendsPaidIn(security.DividendsPaidIn);
                    entity.DIVIDENDPAYMENTPRICECALC = securityEnumTranslator.TranslateDividendPaymentPriceCalculation(security.DividendPaymentPriceCalc);
                    entity.DIVIDENDFIXEDVALUEPERSHARE = security.DividendFixedValuePerShare;
                    entity.PARTICIPATION = security.Participation ? "Y" : "N";
                    entity.PARTICIPATIONCAP = security.ParticipationCap ? "Y" : "N";
                    entity.PARTICIPATIONCAPBASIS = securityEnumTranslator.TranslateParticipationCapBasis(security.ParticipationCapBasis);
                    entity.PARTICIPATIONCAPMULTIPLE = security.ParticipationCapMultiple;
                    entity.PARTICIPANTINCDIVINCAP = security.ParticipationIncludeDividendsInCap ? "Y" : "N";
                    entity.LASTMODDATETIME = DateTime.Now;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODROLEID = roleId;
                    entity.LASTMODEMPSALESREPID = empSRepId;
                    entity.LASTMODCOMPANYFIRMID = companyFirmId;
                    entity.DATECREATED = security.DateCreated;
                    SetSecurityDividendPropertyValues(security, entity);
                    SetSecuritySchedules(security, entity);
                }
                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Security");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error while saving Security");
                    trans.Rollback();
                    return errResult;
                }

                trans.Commit();
            }
            return result;
        }


        [Trace]
        private ISaveResult PersistProposedSecurity(Security security, int userId, int roleId, int empSRepId, int companyFirmId, bool createNew)
        {
            var result = new SaveResult();
            EMS_PROPOSED_SECURITIES entity;
            using (var trans = context.Database.BeginTransaction())
            {
                if (createNew)
                {
                    entity = new EMS_PROPOSED_SECURITIES
                    {
                        COMPANYID = security.CompanyId,
                        DATECREATED = DateTime.Today
                    };
                    context.EMS_PROPOSED_SECURITIES.Add(entity);
                }
                else
                {
                    entity =
                        context.EMS_PROPOSED_SECURITIES.FirstOrDefault(
                            x => x.SECURITYID == security.Id && x.COMPANYID == security.CompanyId);

                    if (entity == null)
                    {
                        result.Errors.Add("Security not found");
                        return result;
                    }
                }

                entity.SECURITYNAME = security.SecurityName;
                entity.TICKERSYMBOL = security.TickerSymbol;
                entity.ISIN = security.ISIN;
                entity.XIEXCHANGEID = security.StockExchange.XIExchangeId;
                entity.INCLUDEINBROKERINTERFACE = security.IncludeInBrokerInterface ? "Y" : "N";
                entity.SECURITYTYPELOOKUPID = security.SecurityType.HasValue
                    ? (decimal?)securityEnumTranslator.TranslateSecurityType(security.SecurityType)
                    : null;
                entity.SERIES = security.Series;
                entity.CONVERSIONRATIO = security.ConversionShares;
                entity.CONVERSIONPRICE = security.ConversionPrice;
                entity.PARVALUE = security.ParValue;
                entity.VOTINGRIGHTS = security.VotingRights ? "Y" : "N";
                entity.CERTIFICATEPREFIX = security.CertificatePrefix;
                entity.NEXTCERTIFICATENUMBER = security.NextCertificateNumber;
                entity.ISDISPGENCERT = security.GeneratedStockCertLink ? "Y" : "N";
                entity.ORIGINALPRICE = security.OriginalPrice;
                entity.INTERESTRATE = security.InterestRate;
                entity.CLIENTSECURITYID = security.ClientSecurityId;
                entity.CONVERSIONSECURITYID = security.ConversionSecurityId;
                entity.ADDITIONALCONVERSIONCOST = security.AdditionalConversionCostPerShare;
                entity.PRINCIPALSUM = security.PrinicipalSum;
                entity.DEBTTERMMONTHS = security.TermMonths;
                entity.OUTSTANDINGPUBLICSHARES = 0;
                entity.DEFAULTMARKETPRICECOLUMN = securityEnumTranslator.TranslateGeneralBasis(security.GeneralBasis);
                entity.CLOSEDDATE = security.ClosedDate;
                entity.SENIORITY = security.Seniority;
                entity.LIQUIDATIONPREFMULTIPLIER = security.LiquidationPrefMultiple;
                entity.PARTICIPATION = security.Participation ? "Y" : "N";
                entity.PARTICIPATIONCAPMULTIPLE = security.ParticipationCapMultiple;
                entity.PREMONEYVALUATION = security.PreMoneyValuation;
                entity.POSTMONEYVALUATION = security.PostMoneyValuation;
                entity.DIVIDENDSPAIDNONCONVERTIBLE = security.DividendsPaidNonConvertible;
                entity.DIVIDENDCOMPOUNDING = security.DividendCompounding.ToDbString();
                entity.DIVIDENDYIELD = security.DividendYield;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODUSERID = userId;
                entity.LASTMODROLEID = roleId;
                entity.LASTMODEMPSALESREPID = empSRepId;
                entity.LASTMODCOMPANYFIRMID = companyFirmId;
                entity.DATECREATED = security.DateCreated;
                entity.VOTINGMULTIPLE = security.VotingMultiple;
                entity.PARTICIPATIONCAP = security.ParticipationCap ? "Y" : "N";
                entity.PARTICIPATIONCAPBASIS = securityEnumTranslator.TranslateParticipationCapBasis(security.ParticipationCapBasis);
                entity.PARTICIPANTINCDIVINCAP = security.ParticipationIncludeDividendsInCap ? "Y" : "N";

                entity.LIQUIDATIONPREFERENCE = security.LiquidationPreference ? "Y" : "N";
                entity.LIQUIDATIONPREFPREFERENCE = securityEnumTranslator.TranslateLiquidationRightsPreference(security.LiquidationRightsPreference);
                entity.LIQUIDATIONPREFPRICEPERSHARE = security.LiquidationPrefPricePerShare;

                entity.REDEMPTIONRIGHTS = security.RedemptionRights ? "Y" : "N";
                entity.REDEMPTIONORIGISSUEPCT = security.RedemptionOriginalIssuePercent;

                entity.DIVIDENDRIGHTS = security.DividendRights ? "Y" : "N";
                entity.DIVIDENDPAYOUT = securityEnumTranslator.TranslateDividendPayout(security.DividendPayout);
                entity.DIVIDENDRATE = security.DividendRate;
                entity.DIVIDENDACCURALDAYS = security.DividendAccrualDays.HasValue ? security.DividendAccrualDays.Value.ToDbString() : null;
                entity.DIVIDENDSPAIDIN = securityEnumTranslator.TranslateDividendsPaidIn(security.DividendsPaidIn);
                entity.DIVIDENDPAIDUPONLIQUIDATION = security.DividendPaidUponLiquidation.ToDbString();
                entity.DIVIDENDPAIDUPONCONVERSION = security.DividendPaidUponConversion.ToDbString();
                entity.DIVIDENDPAIDUPONREDEMPTION = security.DividendPaidUponRedemption.ToDbString();
                entity.DIVIDENDPAYMENTPRICECALC = securityEnumTranslator.TranslateDividendPaymentPriceCalculation(security.DividendPaymentPriceCalc);
                entity.DIVIDENDFIXEDVALUEPERSHARE = security.DividendFixedValuePerShare;
                SetSecurityDividendPropertyValues(security, entity);
                SetSecuritySchedules(security, entity);
                if (this.featureRepository.IsFeatureEnabled(FeatureCode.EnableForeignExchangeRate, security.CompanyId).Enabled)
                {
                    entity.STOCKEXCHANGECURRENCY = security.StockExchangeCurrency;
                }
                try
                {
                    result.RecordsChanged += context.SaveChanges();

                    var createdId = entity.SECURITYID.ToInt();
                    result.CreatedIds.Add(createdId);
                    security.Id = createdId;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving Proposed Security");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error while saving Proposed Security");
                    trans.Rollback();
                    return errResult;
                }

                try
                {
                    SaveAuthorizedSharesForProposedSecurity(security.AuthorizedShares, security.Id, userId, roleId, empSRepId, companyFirmId);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (DuplicateNameException ex)
                {
                    result.Errors.Add(ex.Message);
                    trans.Rollback();
                    return result;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error while saving proposed security related records.");
                    var errResult = new SaveResult();
                    errResult.Errors.Add("Error while saving proposed security.");
                    trans.Rollback();
                    return errResult;
                }

                trans.Commit();
            }
            return result;
        }

        /// <summary>
        /// Helper method used to fix Cap Table Analytics transfer feature problems with string case when
        /// <see cref="Security.DividendsAccrualFrequency"/> and <see cref="Security.DividendsPaidConvertible"/>
        /// properties are certain values.
        /// </summary>
        /// <param name="security">The <see cref="Security"/> business object containing data to be stored.</param>
        /// <param name="entity">The <see cref="BS__EMS_SECURITIES"/> entity instance that will be written to the
        /// underlying data store.</param>
        /// <remarks>This method checks the affected property values and converts them to their appropriate case as needed.
        /// <para>If the value of the <see cref="Security.DividendsAccrualFrequency"/> property is
        /// <see cref="DividendsAccrualFrequencyType.Annually"/> AND the value of the
        /// <see cref="Security.DividendsPaidConvertible"/> property is <see cref="DividendsPaidUponType.Both"/> then those
        /// property values ONLY are stored in the database in pascal case ('Annually' and 'Both'). Otherwise, the values
        /// are stored in all lower-case.</para><para>Hotfix 18.4.2.</para></remarks>
        [Trace]
        private static void SetSecurityDividendPropertyValues(Security security, BS__EMS_SECURITIES entity)
        {
            var usePascalCase = security.DividendsAccrualFrequency == DividendsAccrualFrequencyType.Annually &&
                                security.DividendsPaidConvertible == DividendsPaidUponType.Both;

            entity.DIVIDENDCOMPOUNDINGFREQUENCY = security.DividendsAccrualFrequency.ToDbString(usePascalCase);
            entity.DIVIDENDSPAIDCONVERTIBLE = security.DividendsPaidConvertible.ToDbString(usePascalCase);
        }

        [Trace]
        private static void SetSecurityDividendPropertyValues(Security security, EMS_PROPOSED_SECURITIES entity)
        {
            var usePascalCase = security.DividendsAccrualFrequency == DividendsAccrualFrequencyType.Annually &&
                                security.DividendsPaidConvertible == DividendsPaidUponType.Both;

            entity.DIVIDENDCOMPOUNDINGFREQUENCY = security.DividendsAccrualFrequency.ToDbString(usePascalCase);
            entity.DIVIDENDSPAIDCONVERTIBLE = security.DividendsPaidConvertible.ToDbString(usePascalCase);
        }
        #endregion

        [Trace]
        private void SetSecuritySchedules(Security security, BS__EMS_SECURITIES entity)
        {
            var schedules = security.LiquidationRightsSchedules
                .Concat(security.RedemptionRightsSchedules)
                .Concat(security.DividendRightsSchedules)
                .Select(x => new BS__EMS_SECURITY_SCHEDULE()
                {
                    EXPIRATIONDATE = x.ExpirationDate,
                    STARTDATE = x.StartDate,
                    VALUE = x.Value,
                    SCHEDULETYPE = securityEnumTranslator.TranslateSecurityScheduleType(x.ScheduleType),
                    SECURITYID = security.Id,
                });

            entity.BS__EMS_SECURITY_SCHEDULE.Clear();
            entity.BS__EMS_SECURITY_SCHEDULE.AddRange(schedules);
        }

        [Trace]
        private void SetSecuritySchedules(Security security, EMS_PROPOSED_SECURITIES entity)
        {
            var schedules = security.LiquidationRightsSchedules
                .Concat(security.RedemptionRightsSchedules)
                .Concat(security.DividendRightsSchedules)
                .Select(x => new EMS_PROPOSED_SECURITY_SCHEDULE()
                {
                    EXPIRATIONDATE = x.ExpirationDate,
                    STARTDATE = x.StartDate,
                    VALUE = x.Value,
                    SCHEDULETYPE = securityEnumTranslator.TranslateSecurityScheduleType(x.ScheduleType),
                    PROPOSEDSECURITYID = security.Id,
                });

            entity.EMS_PROPOSED_SECURITY_SCHEDULE.Clear();
            entity.EMS_PROPOSED_SECURITY_SCHEDULE.AddRange(schedules);
        }

        [Transaction]
        public ISaveResult SaveStockSplits(List<StockSplit> splits, int securityId, int userId)
        {
            var result = new SaveResult();
            var translator = new PlanEnumTranslator();
            var securitySplitIds = new List<decimal>();
            foreach (var split in splits)
            {
                BS__EMS_SECURITY_SPLIT entity;
                if (split.Id == 0)
                {

                    if (PreviousUnprocessedSplits(securityId, split.SplitRecordDate.Date))
                    {
                        var errResult = new SaveResult();
                        errResult.Errors.Add("You cannot create a split while there are previous unprocessed splits.");
                        return errResult;
                    }

                    if (UnfinishedSplitsInProgress(securityId))
                    {
                        var errResult = new SaveResult();
                        errResult.Errors.Add("You cannot create a split while there are unfinished splits in progress.");
                        return errResult;
                    }

                    if (PendingOrdersExits(securityId))
                    {
                        var errResult = new SaveResult();
                        errResult.Errors.Add("You cannot create a split while there are pending orders.");
                        return errResult;
                    }

                    entity = new BS__EMS_SECURITY_SPLIT();
                    var key = context.Database.SqlQuery<int>("SELECT SEQ_BS__EMS_SECURITY_SPLIT.NEXTVAL FROM DUAL").FirstOrDefault();
                    entity.SECURITYSPLITID = key;
                    entity.SECURITYID = securityId;
                    context.BS__EMS_SECURITY_SPLITS.Add(entity);
                }
                else
                {
                    entity =
                        context.BS__EMS_SECURITY_SPLITS.FirstOrDefault(
                            x => x.SECURITYSPLITID == split.Id && x.SECURITYID == securityId);

                }
                if (entity != null)
                {
                    securitySplitIds.Add(entity.SECURITYSPLITID);
                    result.CreatedIds.Add(entity.SECURITYSPLITID.ToInt());
                    if (ShouldUpdateStockSplit(entity, split))
                    {
                        entity.SPLITDATE = new DateTime(1900, 1, 1); // This was in the legacy code.
                        entity.RECORDDATE = split.SplitRecordDate.Date;
                        entity.POSTSPLITSHARES = split.ConversionFactorPostSplit;
                        entity.PRESPLITSHARES = split.ConversionFactorPreSplit;
                        entity.SHAREROUNDING = translator.TranslateRoundingRule(split.FractionalShareRounding, "BS__EMS_SECURITY_SPLIT").ToLower();
                        entity.CLIENTSIGNOFF = split.ApprovedForProcessing ? "Y" : "N";
                        entity.PRICEROUNDING = translator.TranslateRoundingRule(split.StockPriceRounding, "BS__EMS_SECURITY_SPLIT").ToLower();
                        entity.PRICEROUNDINGPRECISION = split.PriceRoundingPrecision;
                        entity.DECLARATIONDATE = split.DeclarationDate.Date;
                        entity.PRESERVEFAIRVALUE = "Y"; // Default Value
                        entity.PRESERVEINTRINSICVALUE = "Y"; // Default Value
                        entity.PROCESSED = "N"; // Default values
                        entity.PAYABLEDATE = split.PayableDate.Date;
                        entity.EXDATE = split.ExDate.Date;
                        if (split.ApprovedForProcessing)
                        {
                            entity.SOAAPPROVALDATETIME = DateTime.Now;
                            entity.SOAAPPROVALUSERID = userId;
                        }
                        else
                        {
                            entity.SOAAPPROVALDATETIME = null;
                            entity.SOAAPPROVALUSERID = null;
                        }
                        entity.LASTMODUSERID = userId;
                        entity.LASTMODDATETIME = DateTime.Now;
                    }
                }
            }
            context.BS__EMS_SECURITY_SPLITS.RemoveRange(
                context.BS__EMS_SECURITY_SPLITS.Where(
                    x => x.SECURITYID == securityId && !securitySplitIds.Contains(x.SECURITYSPLITID)));
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error saving stock splits");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while saving stock splits");
                return result;
            }
            return result;
        }

        [Transaction]
        public ISaveResult SaveBlackoutPeriod(BlackoutPeriod period, int securityId, int userId)
        {
            var result = new SaveResult();

            EMS_BLACKOUT_PERIOD entity;
            var translator = new AwardEnumTranslator();
            using (var trans = context.Database.BeginTransaction())
            {

                if (period.Id == 0)
                {
                    entity = new EMS_BLACKOUT_PERIOD();
                    var key =
                        context.Database.SqlQuery<int>("SELECT SEQ_EMS_BLACKOUT_PERIOD.NEXTVAL FROM DUAL")
                            .FirstOrDefault();
                    context.EMS_BLACKOUT_PERIODS.Add(entity);
                    entity.BLACKOUTPERIODID = key;
                    entity.SECURITYID = securityId;
                    entity.LASTMODUSERID = userId;
                    entity.LASTMODDATETIME = DateTime.Now;
                }
                else
                {
                    var categories = context.EMS_BLACKOUT_PERIOD_CATEGORIES.Where(x => x.BLACKOUTPERIODID == period.Id);
                    context.EMS_BLACKOUT_PERIOD_CATEGORIES.RemoveRange(categories);
                    var elections = context.EMS_BLACKOUT_PERIOD_ELECTIONS.Where(x => x.BLACKOUTPERIODID == period.Id);
                    context.EMS_BLACKOUT_PERIOD_ELECTIONS.RemoveRange(elections);
                    entity =
                        context.EMS_BLACKOUT_PERIODS.FirstOrDefault(
                            x => x.BLACKOUTPERIODID == period.Id && x.SECURITYID == securityId);
                }

                if (entity != null)
                {
                    if (entity.BLACKOUTPERIODNAME != period.Name ||
                        entity.IGNORENONSECT16EXEMPS != (period.IgnoreTerminationNonSection16Insiders ? "Y" : "N") ||
                        entity.BEGINDATE != period.BlackoutStart.Date ||
                        entity.ENDDATE != period.BlackoutEnd.Date ||
                        entity.ALLEQUITYHOLDERS != (period.BlackoutAssignment.AllEquityHolders ? "Y" : "N") ||
                        entity.NAMEDEXECUTIVES != (period.BlackoutAssignment.NamedExecutives ? "Y" : "N") ||
                        entity.OFFICERS != (period.BlackoutAssignment.Officers ? "Y" : "N") ||
                        entity.INSIDERS != (period.BlackoutAssignment.Insiders ? "Y" : "N") ||
                        entity.SECTION16INSIDERS != (period.BlackoutAssignment.Section16Insiders ? "Y" : "N") ||
                        entity.DIRECTORS != (period.BlackoutAssignment.Directors ? "Y" : "N") ||
                        entity.TENPERCENTSHAREHOLDERS != (period.BlackoutAssignment.TenPercentShareholders ? "Y" : "N")
                    )
                    {
                        entity.LASTMODUSERID = userId;
                        entity.LASTMODDATETIME = DateTime.Now;
                    }

                    entity.BLACKOUTPERIODNAME = period.Name;
                    entity.IGNORENONSECT16EXEMPS = period.IgnoreTerminationNonSection16Insiders ? "Y" : "N";
                    entity.BEGINDATE = period.BlackoutStart.Date;
                    entity.ENDDATE = period.BlackoutEnd.Date;
                    entity.ALLEQUITYHOLDERS = period.BlackoutAssignment.AllEquityHolders ? "Y" : "N";
                    entity.NAMEDEXECUTIVES = period.BlackoutAssignment.NamedExecutives ? "Y" : "N";
                    entity.OFFICERS = period.BlackoutAssignment.Officers ? "Y" : "N";
                    entity.INSIDERS = period.BlackoutAssignment.Insiders ? "Y" : "N";
                    entity.SECTION16INSIDERS = period.BlackoutAssignment.Section16Insiders ? "Y" : "N";
                    entity.DIRECTORS = period.BlackoutAssignment.Directors ? "Y" : "N";
                    entity.TENPERCENTSHAREHOLDERS = period.BlackoutAssignment.TenPercentShareholders ? "Y" : "N";

                    foreach (var method in period.BlackoutMethods)
                    {
                        var periodElection = new EMS_BLACKOUT_PERIOD_ELECTION();
                        periodElection.BLACKOUTPERIODID = entity.BLACKOUTPERIODID;
                        periodElection.ELECTION = blackoutTrxTranslator.TranslateTransactionType(method);
                        periodElection.LASTMODDATETIME = DateTime.Now;
                        periodElection.LASTMODUSERID = userId;
                        context.EMS_BLACKOUT_PERIOD_ELECTIONS.Add(periodElection);
                    }

                    if (!period.BlackoutAssignment.AllEquityHolders)
                    {
                        foreach (var group in period.ParticipantGroups)
                        {
                            var partGroup = new EMS_BLACKOUT_PERIOD_CATEGORIES();
                            partGroup.BLACKOUTPERIODID = entity.BLACKOUTPERIODID;
                            partGroup.LOOKUPID = group.LookUpId;
                            partGroup.LASTMODUSERID = userId;
                            partGroup.LASTMODDATETIME = DateTime.Now;
                            context.EMS_BLACKOUT_PERIOD_CATEGORIES.Add(partGroup);
                        }
                    }
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    if (period.Id == 0 && entity != null)
                    {
                        result.CreatedIds.Add(entity.BLACKOUTPERIODID.ToInt());
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Database error saving blackout periods");
                    var errResult = new SaveResult();
                    trans.Rollback();
                    errResult.Errors.Add("Error while saving blackout periods");
                    return errResult;
                }
                trans.Commit();
            }

            // Enqueue cancel pending ls sale orders due to the blackout job
            // job will handle blackout period boundaries and all proper cancellation rules
            if (period.BlackoutMethods != null &&
                period.BlackoutMethods.Contains(BlackoutTransactionType.LongShares))
            {
                BackgroundJob.Enqueue<ILongSharesBackgroundJobs>(x => x.CancelPendingBlackoutOrdersForSecurity(securityId));
            }

            return result;
        }

        [Transaction]
        public ISaveResult DeleteBlackoutPeriod(int securityId, int periodId)
        {
            var result = new SaveResult();

            var categories = context.EMS_BLACKOUT_PERIOD_CATEGORIES.Where(x => x.BLACKOUTPERIODID == periodId);
            var elections = context.EMS_BLACKOUT_PERIOD_ELECTIONS.Where(x => x.BLACKOUTPERIODID == periodId);
            var entity = context.EMS_BLACKOUT_PERIODS.FirstOrDefault(x => x.SECURITYID == securityId && x.BLACKOUTPERIODID == periodId);
            if (entity == null)
            {
                result.Errors.Add("Could not find the security to delete.");
                return result;
            }
            try
            {
                context.EMS_BLACKOUT_PERIOD_CATEGORIES.RemoveRange(categories);
                context.EMS_BLACKOUT_PERIOD_ELECTIONS.RemoveRange(elections);
                context.EMS_BLACKOUT_PERIODS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error deleting blackout periods");
                var errResult = new SaveResult();
                errResult.Errors.Add("Error while deleting blackout periods");
                return errResult;
            }

            return result;
        }

        [Transaction]
        public decimal? GetCommonStockLastClosePrice(int companyId)
        {
            var commonStockSecurityType = securityEnumTranslator.TranslateSecurityType(SecurityType.CommonStock);

            var securityPrices = context.BS__EMS_SECURITY_MARKET_PRICES
                .Where(x => x.BS__EMS_SECURITIES.COMPANYID != null
                    && x.BS__EMS_SECURITIES.COMPANYID == companyId
                    && x.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID != null
                    && x.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID == commonStockSecurityType
                    && x.PRICEDATE <= DateTime.Now
                    && x.CLOSEPRICE != null)
                .Select(x => new { x.SECURITYID, x.PRICEDATE, ClosePrice = x.CLOSEPRICE.Value, x.BS__EMS_SECURITIES.TICKERSYMBOL })
                .GroupBy(x => x.SECURITYID)
                .ToDictionary(x => x.Key, x => x.OrderByDescending(y => y.PRICEDATE).FirstOrDefault());

            if (securityPrices == null || !securityPrices.Any()) return null;

            if (securityPrices.Count > 1)
            {
                var tickerSymbol = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.TICKERSYMBOL).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(tickerSymbol))
                {
                    var trimmedTicker = tickerSymbol.Trim();
                    var matchingTickers = securityPrices.Where(x => !string.IsNullOrWhiteSpace(x.Value.TICKERSYMBOL)
                        && trimmedTicker.Equals(x.Value.TICKERSYMBOL.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
                    if (matchingTickers != null && matchingTickers.Count == 1)
                    {
                        return matchingTickers.First().Value.ClosePrice;
                    }
                }

                Log.Error("Company has more than one Common Stock security (Company ID: {CompanyId}, Security IDs: {SecurityIds})", companyId, string.Join(", ", securityPrices.Keys));
                return null;
            }

            return securityPrices.First().Value.ClosePrice;
        }

        [Trace]
        private bool ShouldUpdateStockSplit(BS__EMS_SECURITY_SPLIT oldSplit, StockSplit split)
        {
            var translator = new PlanEnumTranslator();
            var clientSignOff = split.ApprovedForProcessing ? "Y" : "N";
            return (oldSplit.RECORDDATE != split.SplitRecordDate.Date ||
                    oldSplit.POSTSPLITSHARES != split.ConversionFactorPostSplit ||
                    oldSplit.PRESPLITSHARES != split.ConversionFactorPreSplit ||
                    oldSplit.SHAREROUNDING !=
                    translator.TranslateRoundingRule(split.FractionalShareRounding, "BS__EMS_SECURITY_SPLIT").ToLower() ||
                    oldSplit.CLIENTSIGNOFF != clientSignOff ||
                    oldSplit.PRICEROUNDING !=
                    translator.TranslateRoundingRule(split.StockPriceRounding, "BS__EMS_SECURITY_SPLIT").ToLower() ||
                    oldSplit.PRICEROUNDINGPRECISION != split.PriceRoundingPrecision ||
                    oldSplit.DECLARATIONDATE != split.DeclarationDate.Date ||
                    oldSplit.PAYABLEDATE != split.PayableDate.Date ||
                    oldSplit.EXDATE != split.ExDate.Date);
        }

        #region Save Security Auxiliary Methods
        [Trace]
        private void SaveMarketPrices(List<MarketPrice> marketPrices, int securityId, int userId, int roleId, int empSRepId, int companyFirmId)
        {
            // THIS METHOD SHOULD ONLY BE HANDLING CREATING OF PRICES WHILE WE'RE CREATING A NEW SECURITY!!!!
            // LOOK FOR METHOD "ISaveResult SaveMarketPrice" TO UPDATE MARKET PRICE WHEN UPDATING MARKET PRICES.
            // TODO: Handle MSSB association
            var priceDates = new List<DateTime>();
            foreach (var price in marketPrices)
            {
                var entity =
                    context.BS__EMS_SECURITY_MARKET_PRICES.FirstOrDefault(
                        x => x.PRICEDATE == price.PriceDate.Date && x.SECURITYID == securityId);
                if (entity == null)
                {
                    entity = new BS__EMS_SECURITY_MARKET_PRICE();
                    entity.SECURITYID = securityId;
                    context.BS__EMS_SECURITY_MARKET_PRICES.Add(entity);
                }
                entity.PRICEDATE = price.PriceDate.Date;
                entity.HIGHPRICE = price.HighPrice;
                entity.LOWPRICE = price.LowPrice;
                entity.CLOSEPRICE = price.ClosePrice;
                entity.SPECIALPRICE = price.SpecialPrice;
                entity.LASTMODDATETIME = DateTime.Now;
                entity.LASTMODROLEID = roleId;
                entity.LASTMODUSERID = userId;
                entity.LASTMODEMPSALESREPID = empSRepId;
                entity.LASTMODCOMPANYFIRMID = companyFirmId;
                priceDates.Add(entity.PRICEDATE.Date);
            }
            context.BS__EMS_SECURITY_MARKET_PRICES.RemoveRange(
                context.BS__EMS_SECURITY_MARKET_PRICES.Where(
                    x => x.SECURITYID == securityId && !priceDates.Contains(x.PRICEDATE)));
        }

        [Trace]
        private void SaveAuthorizedShares(List<AuthorizedShares> authorizedShares, int securityId, int userId, int roleId, int empSRepId, int companyFirmId)
        {
            var authDates = new List<DateTime>();
            foreach (var share in authorizedShares)
            {
                var entity =
                    context.BS__EMS_SECURITIES_AUTH_SHARES.FirstOrDefault(
                        x => x.AUTHORIZATIONDATE == share.AuthorizationDate.Date && x.SECURITYID == securityId);
                if (entity == null)
                {
                    entity = new BS__EMS_SECURITIES_AUTH_SHARES();
                    entity.SECURITYID = securityId;
                    context.BS__EMS_SECURITIES_AUTH_SHARES.Add(entity);
                }
                entity.AUTHORIZATIONDATE = share.AuthorizationDate.Date;
                entity.AUTHORIZEDSHARES = share.Shares;
                entity.COMMENTS = share.Comment;
                entity.LASTMODROLEID = roleId;
                entity.LASTMODCOMPANYFIRMID = companyFirmId;
                entity.LASTMODEMPSALESREPID = empSRepId;
                entity.LASTMODUSERID = userId;
                authDates.Add(entity.AUTHORIZATIONDATE);
            }
            context.BS__EMS_SECURITIES_AUTH_SHARES.RemoveRange(
                context.BS__EMS_SECURITIES_AUTH_SHARES.Where(
                    x => x.SECURITYID == securityId && !authDates.Contains(x.AUTHORIZATIONDATE)));
        }

        [Trace]
        private void SaveAuthorizedSharesForProposedSecurity(
            List<AuthorizedShares> authorizedShares,
            int proposedSecurityId,
            int userId,
            int roleId,
            int empSRepId,
            int companyFirmId)
        {
            var authDates = new List<DateTime>();
            foreach (var share in authorizedShares)
            {
                var entity =
                    context.EMS_PROPOSED_SECURITY_AUTH_SHARES.FirstOrDefault(
                        x => x.AUTHORIZATIONDATE == share.AuthorizationDate.Date && x.PROPOSEDSECURITYID == proposedSecurityId);
                if (entity == null)
                {
                    entity = new EMS_PROPOSED_SECURITY_AUTH_SHARES();
                    entity.PROPOSEDSECURITYID = proposedSecurityId;
                    context.EMS_PROPOSED_SECURITY_AUTH_SHARES.Add(entity);
                }
                entity.AUTHORIZATIONDATE = share.AuthorizationDate.Date;
                entity.AUTHORIZEDSHARES = share.Shares;
                entity.COMMENTS = share.Comment;
                entity.LASTMODROLEID = roleId;
                entity.LASTMODCOMPANYFIRMID = companyFirmId;
                entity.LASTMODEMPSALESREPID = empSRepId;
                entity.LASTMODUSERID = userId;
                authDates.Add(entity.AUTHORIZATIONDATE);
            }
            context.EMS_PROPOSED_SECURITY_AUTH_SHARES.RemoveRange(
                context.EMS_PROPOSED_SECURITY_AUTH_SHARES.Where(
                    x => x.PROPOSEDSECURITYID == proposedSecurityId && !authDates.Contains(x.AUTHORIZATIONDATE)));
        }

        [Trace]
        private bool PreviousUnprocessedSplits(int securityId, DateTime recordDate)
        {
            var entities =
                context.BS__EMS_SECURITY_SPLITS.Where(
                    x =>
                        x.SECURITYID == securityId
                        && x.RECORDDATE.HasValue
                            ? x.RECORDDATE == recordDate.Date
                            : x.SPLITDATE == recordDate.Date
                        && x.JOBSTATUS == "X");
            return entities.ToList().Count > 0;
        }

        [Trace]
        private bool UnfinishedSplitsInProgress(int securityId)
        {
            var entities =
                context.BS__EMS_SECURITY_SPLITS.Where(
                    x =>
                        x.SECURITYID == securityId
                        && x.JOBSTATUS != "C");
            return entities.ToList().Count > 0;
        }

        [Trace]
        private bool PendingOrdersExits(int securityId)
        {
            var entities = context.EMS_ORDERS.Where(x => x.SECURITYID == securityId).ToList();
            return entities.Count > 0;
        }

        #endregion
    }
}

