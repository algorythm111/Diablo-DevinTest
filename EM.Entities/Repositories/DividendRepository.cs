using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Dividends;
using EM.BusinessLogic.Dividends.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Plans.Enums;
using EM.DTO.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Functions;
using EM.Entities.Helpers;
using EM.Entities.Plans;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class DividendRepository : SessionInfoRepository, IDividendRepository, IFieldLevelRestrictionFilter
    {
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<DividendRepository>();
        private const string Y = "Y";
        private const string N = "N";
        private IAwardRepository _awardRepository;
        private readonly IFeatureRepository _featureRepository;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private Expression<Func<EMS_EQUITYHOLDER, bool>> restrictionPredicate;
        private readonly ITransactionRepository _transactionRepository;

        public DividendRepository(IOracleContext databaseContext, IAwardRepository awardRepository, IFeatureRepository featureRepository,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository, ITransactionRepository transactionRepository)
            : base(databaseContext)
        {
            _awardRepository = awardRepository;
            _featureRepository = featureRepository;
            _fieldLevelRestrictionFilterRepository = fieldLevelRestrictionFilterRepository;
            _transactionRepository = transactionRepository;
        }

        [Trace]
        public (List<DividendAndDeu> dividendsAndDeus, int totalCount) GetDividendsAndDeus(int companyId, int pageSize, int pageNum, Dictionary<string, List<string>> filters,
            DateTime asOfDate, string sortColumn = "RecordDate", bool sortDescending = false, bool loadAll = false, bool isPreview = false)
        {
            var dividendsAndDeus = new List<DividendAndDeu>();
            var isInPreview = isPreview == true ? Y : N;
            var dividends = QueryDividends(companyId, filters, isInPreview);
            var deus = QueryDividendEquivalents(companyId, filters, isInPreview);

            dividendsAndDeus.AddRange(dividends);
            dividendsAndDeus.AddRange(deus);

            sortColumn = ParseDividendAndDeuSortColumns(sortColumn);
            int totalCount = dividendsAndDeus.Count;

            if (sortDescending)
            {
                dividendsAndDeus = dividendsAndDeus.OrderByDescending(x => ReflectionHelper.GetPropertyValue(x, sortColumn)).ToList();
            }
            else
            {
                dividendsAndDeus = dividendsAndDeus.OrderBy(x => ReflectionHelper.GetPropertyValue(x, sortColumn)).ToList();
            }

            if (loadAll)
            {
                dividendsAndDeus = dividendsAndDeus.ToList();
            }
            else
            {
                dividendsAndDeus = dividendsAndDeus.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList();
            }

            return (dividendsAndDeus, totalCount);
        }

        private string ParseDividendAndDeuSortColumns(string sortColumn)
        {
            if (sortColumn.ToLower() == "identifier") return "Identifier";
            if (sortColumn.ToLower() == "planname") return "PlanName";
            if (sortColumn.ToLower() == "recorddate") return "RecordDate";
            if (sortColumn.ToLower() == "paymentdate") return "PaymentDate";
            if (sortColumn.ToLower() == "awardorsecuritytype") return "AwardOrSecurityType";
            if (sortColumn.ToLower() == "paymentmethod") return "PaymentMethod";
            if (sortColumn.ToLower() == "dividendrate") return "DividendRate";
            if (sortColumn.ToLower() == "paymentamountperunit") return "PaymentAmountPerUnit";
            if (sortColumn.ToLower() == "unvestedshares") return "UnvestedShares";
            if (sortColumn.ToLower() == "totalpayment") return "TotalPayment";
            if (sortColumn.ToLower() == "fmvforrecorddate") return "FmvForRecordDate";
            if (sortColumn.ToLower() == "sharespaid") return "SharesPaid";
            return "Id";
        }

        [Trace]
        public List<DividendTransaction> GetDivTransactions(int companyId, int pageSize, int page)
        {
            return GetDividendTransactions(companyId, pageSize, page);
        }

        [Trace]
        public List<DividendTransaction> GetDivEquivTransactions(int companyId, int pageSize, int page)
        {
            return GetDividendEquivalentTransactions(companyId, pageSize, page);
        }

        [Trace]
        public int GetDividendTransactionsCount(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_DIVIDEND_TRANSACT>();

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER) && x.ISINPREVIEW == "N");
            }

            return context.EMS_DIVIDEND_TRANSACTS.AsExpandable().Where(predicate).Count(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
        }

        [Trace]
        public int GetDividendEquivalentTransactionsCount(int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_DIV_EQUIVALENTS>();

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER) && x.ISINPREVIEW == "N");
            }

            return context.EMS_DIV_EQUIVALENTS.AsExpandable().Where(predicate).Count(x => x.EMS_DIV_EQUIV_PAYMENT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId);
        }

        [Trace]
        public ISaveResult SaveDividendEquivalent(DEU dividend)
        {
            var result = new SaveResult();
            var entity = context.EMS_DIV_EQUIV_PAYMENTS.FirstOrDefault(x => x.DIVEQUIVPAYMENTID == dividend.Id);
            if (entity != null)
            {
                entity.PAYMENTDATE = dividend.PaymentDate?.Date;
                try
                {
                    result.RecordsChanged = context.SaveChanges();
                }
                catch (Exception)
                {
                    result.Errors.Add("Error while saving dividend");
                    return result;
                }
            }
            else
            {
                result.Errors.Add("Could not find the dividend equivalent to update");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteDividend(int dividendId, int userId)
        {
            var result = new SaveResult();
            try
            {
                var entities = context.EMS_DIVIDENDS.FirstOrDefault(x => x.DIVIDENDID == dividendId);
                context.EMS_DIVIDENDS.Remove(entities);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to delete Dividend.");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteDividendTransaction(int divTransactionId)
        {
            var result = new SaveResult();
            try
            {
                // First delete the dividend
                RemoveDividendTransaction(divTransactionId);

                // Then delete the security issued if it is stock based.
                // For cash based there wouldn't be a matching DIVIDENDXACTID in the security table.
                var securityEntity =
                    context.BS__EMS_SECURITY_ISSUES.FirstOrDefault(x => x.DIVIDENDXACTID == divTransactionId);
                if (securityEntity != null)
                {
                    context.BS__EMS_SECURITY_ISSUES.Remove(securityEntity);
                }
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to delete dividend transaction(s).");
            }
            return result;
        }

        private void RemoveDividendTransaction(int divTransactionId)
        {
            var entity = context.EMS_DIVIDEND_TRANSACTS.FirstOrDefault(x => x.DIVIDENDXACTID == divTransactionId);
            if (entity != null)
            {
                context.EMS_DIVIDEND_TRANSACTS.Remove(entity);
            }
        }

        [Trace]
        public ISaveResult DeleteDividendEquivalent(int dividendEquivId, int userId, int companyId)
        {
            var result = new SaveResult();
            var errorMsg = string.Empty;
            try
            {
                var divEquivIdParam = new OracleParameter("InDEUPaymentID", OracleDbType.Int64).Value = dividendEquivId;
                var userIdParam = new OracleParameter("InUserId", OracleDbType.Int64).Value = userId;
                var parameters = new[] { divEquivIdParam, userIdParam };
                var divEquiListTrans = context.EMS_DIV_EQUIVALENTS
                .Where(x => x.DIVEQUIVPAYMENTID == dividendEquivId)
                .Select(y => new { y.DIVEQUIVALENTSID, y.RSAWARDID })
                .ToList();

                var divequivnts = new List<DividendEquivalent>();
                foreach (var div in divEquiListTrans)
                {
                    var divequivnt = new DividendEquivalent() { Id = div.DIVEQUIVALENTSID.ToInt(), AwardId = div.RSAWARDID.ToInt() };
                    divequivnts.Add(divequivnt);
                    // Check if devidend already allocated in transfer than restrict user to delete transaction.
                    var grantIds = CheckDividendCanDelete(companyId, div.RSAWARDID.ToInt());
                    if (!string.IsNullOrWhiteSpace(grantIds))
                    {
                        errorMsg = !string.IsNullOrWhiteSpace(errorMsg) ? errorMsg + "," + grantIds : grantIds;
                    }
                }
                if (!string.IsNullOrWhiteSpace(errorMsg))
                {
                    var parts = errorMsg.Split(',').Select(p => p.Trim()).ToList();
                    errorMsg = parts.Count > 3 ? string.Join(", ", parts.Take(3)) + ", ..." : errorMsg;
                    result.Errors.Add($"Please delete the transfer transaction before deleting the dividend for Grant: {errorMsg}");
                    return result;
                }
                context.Database.ExecuteSqlCommand(
                "BEGIN pkg_ems_deu.SP_EMS_RemoveDEUs_banking(InDEUPaymentID => :InDEUPaymentID, InUserid => :InUserId); END;",
                parameters);
                var vestingScheduleIds =
                    context.EMS_DIV_EQUIVALENTS.Where(x => x.DIVEQUIVPAYMENTID == dividendEquivId)
                        .Select(x => x.VESTINGSCHEDULEID)
                        .ToList();

                var divequivalentsIDs =
                    context.EMS_DIV_EQUIVALENTS.Where(x => x.DIVEQUIVPAYMENTID == dividendEquivId)
                        .Select(x => x.DIVEQUIVALENTSID)
                        .ToList();
                var rsCancellationIds = context.EMS_DEU_CANCELLATIONS.Where(x => divequivalentsIDs.Contains(x.DIVEQUIVALENTSID))
                    .Select(x => x.RSCANCELLATIONID).ToList();
                var rsEntities = context.EMS_RS_AWARD_CANCELLATIONS.Where(x => rsCancellationIds.Contains(x.RSCANCELLATIONID) && x.DEUISSUEDPOSTPERFEVENT == "Y" && x.SHARESCANCELLED == 0);
                context.EMS_RS_AWARD_CANCELLATIONS.RemoveRange(rsEntities);

                var entities =
                    context.BS__EMS_VESTING_SCHEDULES.Where(x => vestingScheduleIds.Contains(x.VESTINGSCHEDULEID));
                context.BS__EMS_VESTING_SCHEDULES.RemoveRange(entities);
                var divEquivEntities = context.EMS_DIV_EQUIV_PAYMENTS.FirstOrDefault(x => x.DIVEQUIVPAYMENTID == dividendEquivId);
                context.EMS_DIV_EQUIV_PAYMENTS.Remove(divEquivEntities);
                result.RecordsChanged = context.SaveChanges();
                ResidualRecalculation(companyId, divequivnts);

            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to delete Dividend Equivalent");
            }
            return result;
        }
        private string CheckDividendCanDelete(int companyId, int rsawardid)
        {
            var finalMsg = string.Empty;
            if (_featureRepository.IsFeatureEnabled(FeatureCode.EnableGrantTransfer, companyId).Enabled)
            {
                
                var lstTransfer = _transactionRepository.GetTransferGrantsForGrant(companyId, rsawardid);
                if (lstTransfer != null && lstTransfer.Any(x => x.TransferToDividends > 0))
                {
                    // Return error message
                    var transferGrantIds = lstTransfer
                            .Where(l => l.TransferToDividends > 0)
                            .Select(s => s.TransferFromGrantNumber).Distinct().ToList();

                    finalMsg = string.Join(",", transferGrantIds);

                }
            }
            return finalMsg;
        }

        private void ResidualRecalculation(int companyId, List<DividendEquivalent> divEquiListTrans)
        {
            bool enableDividendProcessingNextgen = _featureRepository.IsFeatureEnabled(FeatureCode.EnableDividendProcessingNextgen, companyId).Enabled;
            bool enableResidualCarryForward = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
               .Select(x => x.ENABLERESIDUALCARRYFORWARD).FirstOrDefault() == Y;

            if (enableDividendProcessingNextgen && enableResidualCarryForward)
            {
                foreach (var divEquiListTran in divEquiListTrans)
                {
                    var divEquivIdTransParam = new OracleParameter("p_DeletedDIVEQUIVALENTSID", OracleDbType.Int64).Value = divEquiListTran.Id;
                    var rsAwardIdParam = new OracleParameter("p_RSAWARDID", OracleDbType.Int64).Value = divEquiListTran.AwardId;
                    var residualParameters = new[] { divEquivIdTransParam, rsAwardIdParam };
                    context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_deu.P_EMS_RecalculateResiduals(p_DeletedDIVEQUIVALENTSID => :p_DeletedDIVEQUIVALENTSID, p_RSAWARDID => :p_RSAWARDID); END;",
                    residualParameters);
                }
            }
        }

        [Trace]
        public ISaveResult DeleteDividendEquivalentTransaction(int dividendEquivId, int companyId)
        {
            var result = new SaveResult();
            try
            {
                var divEquiListTran = context.EMS_DIV_EQUIVALENTS
               .Where(x => x.DIVEQUIVALENTSID == dividendEquivId)
               .Select(y => new { y.DIVEQUIVALENTSID, y.RSAWARDID })
               .FirstOrDefault();

                var lstTransfer = divEquiListTran?.RSAWARDID.ToInt() != null
                ? _transactionRepository.GetTransferGrantsForGrant(companyId, divEquiListTran.RSAWARDID.ToInt())
                : null;
                var errorMsg = CheckDividendCanDelete(companyId, divEquiListTran.RSAWARDID.ToInt());
                if (!string.IsNullOrWhiteSpace(errorMsg))
                {
                    result.Errors.Add($"Please delete the transfer transaction before deleting the dividend for Grant: {errorMsg}");
                    return result;
                }

                var rsCancellationIds = context.EMS_DEU_CANCELLATIONS.Where(x => dividendEquivId == x.DIVEQUIVALENTSID)
                    .Select(x => x.RSCANCELLATIONID).ToList();
                var rsEntities = context.EMS_RS_AWARD_CANCELLATIONS.Where(x => rsCancellationIds.Contains(x.RSCANCELLATIONID) && x.DEUISSUEDPOSTPERFEVENT == "Y" && x.SHARESCANCELLED == 0);
                context.EMS_RS_AWARD_CANCELLATIONS.RemoveRange(rsEntities);

                var divEquivIdParam = new OracleParameter("InDEUID", OracleDbType.Int64).Value = dividendEquivId;
                var parameters = new[] { divEquivIdParam };
                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_deu.SP_EMS_RemoveDEU_banking(InDEUID => :InDEUID); END;",
                    parameters);

                var vestingScheduleIds = context.EMS_DIV_EQUIVALENTS.Where(x => x.DIVEQUIVALENTSID == dividendEquivId && x.ISINPREVIEW == "N").Select(x => x.VESTINGSCHEDULEID).ToList();
                var entities =
                    context.BS__EMS_VESTING_SCHEDULES.Where(x => vestingScheduleIds.Contains(x.VESTINGSCHEDULEID));
                context.BS__EMS_VESTING_SCHEDULES.RemoveRange(entities);

                var divequivnts = new List<DividendEquivalent>();
                {
                    var divequivnt = new DividendEquivalent() { Id = divEquiListTran.DIVEQUIVALENTSID.ToInt(), AwardId = divEquiListTran.RSAWARDID.ToInt() };
                    divequivnts.Add(divequivnt);
                }
                RemoveDeuTransaction(result, dividendEquivId);
                result.RecordsChanged = context.SaveChanges();
                ResidualRecalculation(companyId, divequivnts);
            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to delete Dividend Equivalent");
            }
            return result;
        }

        private void RemoveDeuTransaction(SaveResult result, int dividendEquivId, string isInPreview = N)
        {
            var divEntity = context.EMS_DIV_EQUIVALENTS.FirstOrDefault(x => x.DIVEQUIVALENTSID == dividendEquivId);
            if (divEntity != null)
            {
                var divPayment = divEntity.DIVEQUIVPAYMENTID;
                context.EMS_DIV_EQUIVALENTS.Remove(divEntity);
                result.RecordsChanged = context.SaveChanges();
                var divPaymentCount = context.EMS_DIV_EQUIVALENTS.Count(x => x.DIVEQUIVPAYMENTID == divPayment);
                if (divPaymentCount == 0)
                {
                    context.EMS_DIV_EQUIV_PAYMENTS.Remove(
                        context.EMS_DIV_EQUIV_PAYMENTS.FirstOrDefault(x => x.DIVEQUIVPAYMENTID == divPayment && x.ISINPREVIEW == isInPreview));
                }
            }
        }

        [Trace]
        public Dividend GetDividendDetails(int dividendId, int companyId, bool isPreviewDetail = false)
        {
            var dividend = new Dividend();
            var dividendTranslator = new DividendEnumTranslator();
            var awardTypeTranslator = new AwardEnumTranslator();
            var planEnumTranslator = new PlanEnumTranslator();

            var divPredicate = PredicateBuilder.True<EMS_DIVIDEND>();
            divPredicate = divPredicate.And(x => x.DIVIDENDID == dividendId);

            if (restrictionPredicate != null)
            {
                divPredicate = divPredicate.And(x => x.EMS_DIVIDEND_TRANSACT.Any(
                    t => t.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(t.EMS_EQUITYHOLDER)));
            }

            var div = context.EMS_DIVIDENDS.AsExpandable().Where(divPredicate).Select(x => new
            {
                id = x.DIVIDENDID,
                planId = x.STOCKOPTIONPLANID,
                dividendDate = x.DIVIDENDDATE,
                FmvForRecordDate = x.MARKETPRICE,
                paymentDate = x.DIVIDENDISSUEDATE,
                dividendType = x.DIVIDENDTYPE,
                cashPerShare = x.CASHPERSHARE,
                dividendRate = x.DIVIDENDRATE,
                appliesTo = x.AWARDORSECURITY,
                rSTypeCode = x.RESTRICTEDSTOCKTYPECODE,
                identifier = x.DIVIDENDIDENTIFIER,
                companyId = x.BS__EMS_SECURITIES.COMPANYID,
                declarationDate = x.DECLARATIONDATE,
                securityId = x.SECURITYID,
                securityTypeId = x.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID,
                securityCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                taxableCompFmv = x.TAXABLECOMPFMV,
                roundingRule = x.DIVIDENDROUNDINGRULE
            }).FirstOrDefault();
            if (div != null)
            {
                dividend.Id = div.id.ToInt();
                dividend.StockOptionPlanId = div.planId.ToInt();
                dividend.RecordDate = div.dividendDate.Date;
                dividend.FmvForRecordDate = div.FmvForRecordDate;
                if (div.rSTypeCode != null)
                    dividend.GrantType = awardTypeTranslator.TranslateAwardType(div.rSTypeCode);
                dividend.PaymentDate = div.paymentDate?.Date;
                dividend.PaymentMethod = awardTypeTranslator.TranslateDividendEquivalentType(div.dividendType);
                dividend.DividendRate = div.dividendRate;
                dividend.SecurityCurrency = div.securityCurrency;

                if (isPreviewDetail)
                {
                    dividend.TaxableCompFMV = div.taxableCompFmv;
                    dividend.SecurityId = (int)div.securityId;
                    dividend.DividendRoundingRule = div.roundingRule != null ? planEnumTranslator.TranslateRoundingRule(div.roundingRule) : RoundingRule.Down;
                }
                // if dividendRate is null, it must be cash per share
                if (dividend.DividendRate == null)
                {
                    dividend.PaymentAmountPerUnit = div.cashPerShare;
                }
                if (dividend.AppliesTo == DividendAppliesTo.Security)
                {
                    if (div.securityTypeId.HasValue)
                    {
                        dividend.AwardOrSecurityType =
                            context.BS__LOOKUP_VALUES.Where(
                                y => y.LOOKUPCATEGORYID == 11 && y.LOOKUPID == div.securityTypeId.Value)
                                .Select(y => y.VALUE)
                                .FirstOrDefault();
                    }
                }
                if (dividend.AppliesTo == DividendAppliesTo.Grant)
                {
                    dividend.AwardOrSecurityType = div.rSTypeCode;
                }

                if (div.declarationDate.HasValue) dividend.DeclarationDate = div.declarationDate.Value.Date;
                dividend.AppliesTo = dividendTranslator.TranslateDividendAppliesTo(div.appliesTo);
                dividend.RestrictedStockTypeCode = !string.IsNullOrEmpty(div.rSTypeCode) ? awardTypeTranslator.TranslateAwardType(div.rSTypeCode) : (AwardType?)null;
                dividend.Identifier = div.identifier;

                var predicateTran = PredicateBuilder.True<EMS_DIVIDEND_TRANSACT>();
                predicateTran = predicateTran.And(tran => tran.DIVIDENDID == dividendId);

                if (restrictionPredicate != null)
                {
                    predicateTran = predicateTran.And(x => x.EMS_EQUITYHOLDER != null
                        && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER));
                }

                var entities = context.EMS_DIVIDEND_TRANSACTS.AsExpandable().Where(predicateTran).Select(x => new
                {
                    transactId = x.DIVIDENDXACTID,
                    equityHolderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                    equityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    RESTRICTEDSTOCKTYPECODE = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.RESTRICTEDSTOCKTYPECODE),
                    GrantDate = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.AWARDDATE),
                    AwardNumber = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.AWARDNUMBER),
                    seqNumber = x.DIVSEQUENCENUMBER,
                    sharesHeld = x.SHARESHELD,
                    payout = x.TOTALDIVIDENDVALUE,
                    dividendEquivalentId = x.DIVIDENDXACTID,
                    taxableComp = x.TAXABLECOMP,
                    sharesIssued = x.TOTALSHARESISSUED,
                    awardId = x.AWARDID,
                    securityCurrency = x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY
                }).ToList();
                var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
                foreach (var entity in entities)
                {
                    var transaction = new DividendTransaction();
                    transaction.Id = entity.transactId.ToInt();
                    transaction.EquityHolderId = entity.equityHolderId.ToInt();
                    var equityHolderIdParam = new OracleParameter("equityholderid", OracleDbType.Int64).Value = entity.equityHolderId;
                    var parameters = new[] { equityHolderIdParam };
                    transaction.Name = context.Database.SqlQuery<string>("SELECT F_EMS_EQUITYHOLDER_NAME(:equityholderid,'F') FROM dual", parameters).FirstOrDefault();
                    transaction.Location =
                        context.Database.SqlQuery<string>(
                            "SELECT F_EMS_EQH_LOOKUP_VALUE(:equityholderid, sysdate, 4) from dual", parameters)
                            .FirstOrDefault();
                    if (dividend.AppliesTo == DividendAppliesTo.Grant)
                    {
                        transaction.RestrictedStockTypeCode = entity.RESTRICTEDSTOCKTYPECODE == "U"
                        ? "RSU" : awardTypeTranslator.TranslateAwardType(entity.RESTRICTEDSTOCKTYPECODE).ToString();
                        transaction.GrantType = awardTypeTranslator.TranslateAwardType(entity.RESTRICTEDSTOCKTYPECODE).ToString();
                        transaction.RSTypeCode = (entity.RESTRICTEDSTOCKTYPECODE != null) ? awardTypeTranslator.TranslateAwardType(entity.RESTRICTEDSTOCKTYPECODE).ToString() : null;
                        transaction.AwardId = entity.awardId;
                        transaction.AwardNumber = entity.AwardNumber;
                        transaction.AwardDate = entity.GrantDate;
                        var awardEntity =
                            context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId && x.RSAWARDID == entity.awardId)
                                .Select(x => new
                                {
                                    x.PERFAWARDTYPEID,
                                    x.PERFSCHEDULEID
                                }).FirstOrDefault();
                        if (awardEntity != null && awardEntity.PERFAWARDTYPEID.ToInt() != 0)
                        {
                            var autoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.COMPANYID == companyId && y.PERFSCHEDULEID == awardEntity.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == Y;
                            transaction.GrantType = _awardRepository.DetermineBankingOrMultiplier(awardEntity.PERFAWARDTYPEID.ToInt(), transaction.GrantType, autoGenerated);
                        }
                    }
                    if (isPreviewDetail)
                    {
                        transaction.StockOptionPlanId = dividend.StockOptionPlanId;
                    }
                    transaction.EquityHolderCode = entity.equityHolderCode;
                    transaction.SharesHeld = entity.sharesHeld;
                    transaction.TotalPayment = isPreviewDetail ? Math.Round(entity.payout, 6) : entity.payout;
                    transaction.SharesPaid = entity.sharesIssued;
                    transaction.SequenceNumber = entity.seqNumber;
                    transaction.IsProcessed = false;
                    if (multicurrencyEnabled)
                    {
                        transaction.SecurityCurrency = entity.securityCurrency;
                    }
                    if (isPreviewDetail && dividend.FmvForRecordDate != null)
                    {
                        transaction.CalcPrice = dividend.FmvForRecordDate;
                    }
                    dividend.Transactions.Add(transaction);
                }
            }
            return dividend;
        }

        [Trace]
        public DEU GetDividendEquivalentDetails(int dividendId, int companyId, bool isPreviewDetail = false)
        {
            var dividend = new DEU();
            var awardTypeTranslator = new AwardEnumTranslator();

            var divEquivPredicate = PredicateBuilder.True<EMS_DIV_EQUIV_PAYMENT>();

            divEquivPredicate = divEquivPredicate.And(x => x.DIVEQUIVPAYMENTID == dividendId);
            if (restrictionPredicate != null)
            {
                divEquivPredicate = divEquivPredicate.And(x => x.EMS_DIV_EQUIVALENTS.Any(
                    d => d.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(d.EMS_RS_AWARD.EMS_EQUITYHOLDER)));
            }

            var div = context.EMS_DIV_EQUIV_PAYMENTS.AsExpandable().FirstOrDefault(divEquivPredicate);
            if (div != null)
            {
                dividend.Id = div.DIVEQUIVPAYMENTID.ToInt();
                dividend.StockOptionPlanId = div.STOCKOPTIONPLANID.ToInt();
                dividend.RecordDate = div.DIVDATE;
                dividend.FmvForRecordDate = div.FMV;
                dividend.SecurityCurrency = div.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY;
                dividend.PaymentDate = div.PAYMENTDATE;
                dividend.GrantType = awardTypeTranslator.TranslateAwardType(div.RESTRICTEDSTOCKTYPECODE);
                dividend.Identifier = div.DIVEQUIVALENTIDENTIFIER;
                dividend.PaymentMethod = awardTypeTranslator.TranslateDividendEquivalentType(div.DIVEQUIV);
                dividend.PaymentAmountPerUnit = dividend.PaymentMethod == DividendEquivalentType.Cash || dividend.PaymentMethod == DividendEquivalentType.CashAccrued
                    ? div.CASHPAYMENTRATE
                    : div.SHAREPAYMENTRATE;

                var predicateDeu = PredicateBuilder.True<EMS_DIV_EQUIVALENTS>();
                predicateDeu = predicateDeu.And(deu => deu.DIVEQUIVPAYMENTID == dividendId);

                if (restrictionPredicate != null)
                {
                    predicateDeu = predicateDeu.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null
                        && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER));
                }

                var entities = context.EMS_DIV_EQUIVALENTS.AsExpandable().Where(predicateDeu).GroupJoin(
                    context.EMS_DIV_EQUIVALENTS,
                    x => x.RSAWARDID,
                    e => e.RSAWARDID,
                    (x, e) => new
                    {
                        divEquivalentsId = x.DIVEQUIVALENTSID,
                        rsawardId = x.RSAWARDID,
                        equityHolderId = x.EMS_RS_AWARD.EQUITYHOLDERID,
                        equityHolderCode = x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                        awardDate = x.EMS_RS_AWARD.AWARDDATE,
                        awardNumber = x.EMS_RS_AWARD.AWARDNUMBER,
                        seqNumber = x.DESEQUENCENUMBER,
                        rsTypeCode = x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                        unvestedUnits = x.UNVESTEDUNITS,
                        payout = x.DIVIDEND,
                        cancelled = x.DECANCELLED,
                        taxableCompt = x.DIVIDEND,
                        divididendEquivId = x.DIVEQUIVALENTSID,
                        divEquiv = x.EMS_DIV_EQUIV_PAYMENT.DIVEQUIV,
                        nrshares = x.NRSHARES,
                        perfAwardTypeId = x.EMS_RS_AWARD.PERFAWARDTYPEID,
                        perfScheduleId = x.EMS_RS_AWARD.PERFSCHEDULEID,
                        securityCurrency = x.EMS_DIV_EQUIV_PAYMENT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                        residualAmount = x.RESIDUALAMOUNT,
                        perviousResidualAmount = x.PREVIOUSRESIDUALAMOUNT
                    });

                var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
                foreach (var entity in entities)
                {
                    var transaction = new DividendTransaction();
                    transaction.CurrentResidualAmount = entity.residualAmount;
                    transaction.PreviousResidualAmount = entity.perviousResidualAmount;
                    transaction.Id = entity.divEquivalentsId.ToInt();
                    transaction.AwardId = entity.rsawardId;
                    transaction.EquityHolderId = entity.equityHolderId.ToInt();
                    transaction.EquityHolderCode = entity.equityHolderCode;
                    transaction.AwardDate = entity.awardDate;
                    transaction.AwardNumber = entity.awardNumber;
                    transaction.SequenceNumber = entity.seqNumber;
                    transaction.GrantType = awardTypeTranslator.TranslateAwardType(entity.rsTypeCode).ToString();
                    transaction.RSTypeCode = awardTypeTranslator.TranslateAwardType(entity.rsTypeCode).ToString();
                    if (isPreviewDetail)
                    {
                        transaction.CalcPrice = dividend.FmvForRecordDate;
                        transaction.StockOptionPlanId = dividend.StockOptionPlanId;
                    }

                    if (entity.perfAwardTypeId.ToInt() != 0)
                    {
                        var autoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.COMPANYID == companyId && y.PERFSCHEDULEID == entity.perfScheduleId).Max(y => y.AUTOGENERATED) == Y;
                        transaction.GrantType = _awardRepository.DetermineBankingOrMultiplier(entity.perfAwardTypeId.ToInt(), transaction.GrantType, autoGenerated);
                    }

                    if (isPreviewDetail)
                    {
                        transaction.HideCheckbox = (from e in context.EMS_DIV_EQUIVALENTS
                                                    join p in context.EMS_DIV_EQUIV_PAYMENTS
                                                        on e.DIVEQUIVPAYMENTID equals p.DIVEQUIVPAYMENTID
                                                    where e.RSAWARDID == entity.rsawardId &&
                                                          p.DIVDATE == dividend.RecordDate &&
                                                          p.DIVEQUIV == div.DIVEQUIV &&
                                                          p.RESTRICTEDSTOCKTYPECODE == entity.rsTypeCode &&
                                                          e.ISINPREVIEW == "N" &&
                                                          p.ISINPREVIEW == "N"
                                                    select e.RSAWARDID).Any();
                    }

                    var equityHolderIdParam = new OracleParameter("equityholderid", OracleDbType.Int64).Value = entity.equityHolderId;
                    var parameters = new[] { equityHolderIdParam };
                    transaction.Name = context.Database.SqlQuery<string>("SELECT F_EMS_EQUITYHOLDER_NAME(:equityholderid,'F') FROM dual", parameters).FirstOrDefault();
                    transaction.Location =
                        context.Database.SqlQuery<string>(
                            "SELECT F_EMS_EQH_LOOKUP_VALUE(:equityholderid, sysdate, 4) from dual", parameters)
                            .FirstOrDefault();
                    transaction.RestrictedStockTypeCode = entity.rsTypeCode == "U"
                        ? "RSU"
                        : entity.rsTypeCode;
                    transaction.SharesHeld = entity.unvestedUnits;

                    if (isPreviewDetail && entity.payout != null)
                    {
                        transaction.TotalPayment = Math.Round((decimal)entity.payout, 6);
                    }
                    else
                        transaction.TotalPayment = entity.payout;
                    var paymentId = new OracleParameter("InDEUID", OracleDbType.Int64).Value = transaction.Id;
                    var parameter = new[] { paymentId };
                    var isProcessed =
                          context.Database.SqlQuery<string>(
                              "SELECT pkg_ems_deu.F_EMS_ISDEU_PROCESSED(:InDEUID) FROM DUAL", parameter)
                              .FirstOrDefault();
                    transaction.IsProcessed = isProcessed == Y;
                    transaction.SharesPaid = entity.divEquiv == "C" || entity.divEquiv == "A" ? null : entity.nrshares;
                    var divEquivId = new OracleParameter("divequivalentsid", OracleDbType.Int64).Value = entity.divididendEquivId;
                    parameters = new[] { divEquivId };
                    transaction.VestedUnits =
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_DEU.F_EMS_DEU_VESTED_PER_SCHEDULE(:divequivalentsid, sysdate) FROM DUAL", parameters)
                            .FirstOrDefault() -
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid,sysdate, 'CANP') FROM DUAL", parameters)
                            .FirstOrDefault() +
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_DEU.get_sharesIncremental_deu(:divequivalentsid, sysdate) FROM DUAL", parameters)
                            .FirstOrDefault();
                    transaction.UnvestedUnits =
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_DEU.F_EMS_DEU_UNVSTED_PER_SCHEDULE(:divequivalentsid, sysdate) FROM DUAL", parameters)
                            .FirstOrDefault() -
                        context.Database.SqlQuery<decimal>(
                            "SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid, sysdate, 'T') FROM DUAL", parameters)
                            .FirstOrDefault();
                    transaction.CancelledShares = context.Database.SqlQuery<decimal?>(
                                                          "SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid,sysdate) FROM DUAL",
                                                          parameters)
                                                      .FirstOrDefault();
                    if (multicurrencyEnabled)
                    {
                        transaction.SecurityCurrency = entity.securityCurrency;
                    }
                    var awardDetails = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == transaction.AwardId).Select(x => new { x.PERFSCHEDULEID, x.RESTRICTEDSTOCKTYPECODE }).FirstOrDefault();
                    var isHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == awardDetails.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL);
                    if (transaction.RSTypeCode == "PSUB" && isHybridModel == "Y")
                    {
                        transaction.RSTypeCode = "PSUH";
                    }
                    if (transaction.GrantType == "PSUB" && isHybridModel == "Y")
                    {
                        transaction.GrantType = "PSUH";
                    }
                    dividend.Transactions.Add(transaction);
                }
            }
            return dividend;
        }

        [Trace]
        public ISaveResult CreateDividend(Dividend dividend, int companyId, int userId)
        {
            var result = new SaveResult();
            var setResult = new SaveResult();
            var planIds = new List<int>();
            if (dividend.AppliesTo == DividendAppliesTo.Security)
            {
                result = CreateSecurityDividendSet(dividend, userId);
                return result;
            }

            if (dividend.StockOptionPlanId != 0)
            {
                if (dividend.RestrictedStockTypeCode == AwardType.ALL)
                {
                    setResult = CreateDividendSet(dividend, AwardType.RSA, userId);
                    result.CreatedIds.AddRange(setResult.CreatedIds);
                    result.Errors.ToList().AddRange(setResult.Errors.ToList());

                    setResult = CreateDividendSet(dividend, AwardType.RSU, userId);
                    result.CreatedIds.AddRange(setResult.CreatedIds);
                    result.Errors.ToList().AddRange(setResult.Errors.ToList());

                    setResult = CreateDividendSet(dividend, AwardType.RSP, userId);
                    result.CreatedIds.AddRange(setResult.CreatedIds);
                    result.Errors.ToList().AddRange(setResult.Errors.ToList());

                    setResult = CreateDividendSet(dividend, AwardType.PSU, userId);
                    result.CreatedIds.AddRange(setResult.CreatedIds);
                    result.Errors.ToList().AddRange(setResult.Errors.ToList());

                    setResult = CreateDividendSet(dividend, AwardType.PSS, userId);
                    result.CreatedIds.AddRange(setResult.CreatedIds);
                    result.Errors.ToList().AddRange(setResult.Errors.ToList());
                }
                else if (dividend.RestrictedStockTypeCode != null) return CreateDividendSet(dividend, dividend.RestrictedStockTypeCode.Value, userId);
                return result;
            }
            var ids = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => x.STOCKOPTIONPLANID).ToList();
            foreach (var id in ids)
            {
                planIds.Add(id.ToInt());
            }
            foreach (var id in planIds)
            {
                dividend.StockOptionPlanId = id;
                setResult = CreateDividendSet(dividend, AwardType.RSA, userId);
                result.CreatedIds.AddRange(setResult.CreatedIds);
                result.Errors.ToList().AddRange(setResult.Errors.ToList());

                setResult = CreateDividendSet(dividend, AwardType.RSU, userId);
                result.CreatedIds.AddRange(setResult.CreatedIds);
                result.Errors.ToList().AddRange(setResult.Errors.ToList());

                setResult = CreateDividendSet(dividend, AwardType.RSP, userId);
                result.CreatedIds.AddRange(setResult.CreatedIds);
                result.Errors.ToList().AddRange(setResult.Errors.ToList());

                setResult = CreateDividendSet(dividend, AwardType.PSU, userId);
                result.CreatedIds.AddRange(setResult.CreatedIds);
                result.Errors.ToList().AddRange(setResult.Errors.ToList());

                setResult = CreateDividendSet(dividend, AwardType.PSS, userId);
                result.CreatedIds.AddRange(setResult.CreatedIds);
                result.Errors.ToList().AddRange(setResult.Errors.ToList());
            }
            return result;
        }

        [Trace]
        public ISaveResult CreateDividendEquivalent(DEU dividend, int companyId, int userId)
        {
            var result = new SaveResult();
            var setResult = new SaveResult();

            var roundingRule = GetVestingRoundingRule(dividend.StockOptionPlanId);

            if (dividend.StockOptionPlanId != 0)
            {
                if (dividend.GrantType == AwardType.ALL)
                {
                    setResult = CreatePaymentSet(dividend, AwardType.RSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.CRSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.PSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.CPSU, roundingRule, userId);
                    result.Add(setResult);
                }
                else if (dividend.GrantType != null)
                {
                    return CreatePaymentSet(dividend, dividend.GrantType.Value, roundingRule, userId);
                }
                return result;
            }
            var planIds = context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => x.STOCKOPTIONPLANID).ToList();
            foreach (var id in planIds)
            {
                dividend.StockOptionPlanId = id.ToInt();
                if (dividend.GrantType == AwardType.ALL)
                {
                    setResult = CreatePaymentSet(dividend, AwardType.RSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.CRSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.PSU, roundingRule, userId);
                    result.Add(setResult);

                    setResult = CreatePaymentSet(dividend, AwardType.CPSU, roundingRule, userId);
                    result.Add(setResult);
                }
                else if (dividend.GrantType != null)
                {
                    setResult = CreatePaymentSet(dividend, dividend.GrantType.Value, roundingRule, userId);
                    result.Add(setResult);
                }
            }
            return result;
        }

        [Trace]
        public DEUVestingScheduleDetails GetDeuVestingScheduleDetails(int divEquivId, int companyId)
        {
            var deuVestingScheduleDetails = new DEUVestingScheduleDetails();

            // load as of dates for vesting schedule 
            var asOfDateEntities = (from v in context.BS__EMS_VESTING_SCHEDULES
                                    join d in context.EMS_DIV_EQUIVALENTS
                                        on v.VESTINGSCHEDULEID equals d.VESTINGSCHEDULEID
                                    where d.DIVEQUIVALENTSID == divEquivId && d.ISINPREVIEW == "N"
                                    select new
                                    {
                                        v.ASOFDATE
                                    }).OrderByDescending(v => v.ASOFDATE).ToList();


            foreach (var asOfDateEntity in asOfDateEntities)
            {
                deuVestingScheduleDetails.VestingScheduleAsOfDates.Add(asOfDateEntity.ASOFDATE);
            }

            // load basic information
            var deuEntity = (from de in context.EMS_DIV_EQUIVALENTS
                             join p in context.EMS_DIV_EQUIV_PAYMENTS
                             on de.DIVEQUIVPAYMENTID equals p.DIVEQUIVPAYMENTID
                             join rs in context.EMS_RS_AWARDS
                             on de.RSAWARDID equals rs.RSAWARDID
                             where de.DIVEQUIVALENTSID == divEquivId && de.ISINPREVIEW == "N" && p.ISINPREVIEW == "N"
                             select new
                             {
                                 de.DESEQUENCENUMBER,
                                 de.NRSHARES,
                                 de.DIVDATE,
                                 de.RSAWARDID,
                                 rs.AWARDNUMBER,
                                 p.DEVESTINGMETHOD,
                                 p.DIVEQUIV,
                                 de.RESIDUALAMOUNT,
                                 de.PREVIOUSRESIDUALAMOUNT,
                             }).FirstOrDefault();

            if (deuEntity?.DEVESTINGMETHOD == "E")
            {
                deuVestingScheduleDetails.DEVestMethod = "Entire";
            }
            else if (deuEntity?.DEVESTINGMETHOD == "R")
            {
                deuVestingScheduleDetails.DEVestMethod = "Remaining";
            }
            else if (deuEntity?.DEVESTINGMETHOD == "U")
            {
                deuVestingScheduleDetails.DEVestMethod = "Unvested";
            }

            deuVestingScheduleDetails.DivEquivType = deuEntity?.DIVEQUIV;
            deuVestingScheduleDetails.DESequenceNumber = deuEntity?.DESEQUENCENUMBER;
            deuVestingScheduleDetails.GrantNumber = deuEntity?.AWARDNUMBER;
            deuVestingScheduleDetails.DividendEquivalentUnits = deuEntity?.NRSHARES;
            deuVestingScheduleDetails.RecordDate = deuEntity?.DIVDATE;

            var p1 = new OracleParameter("InDEUID", OracleDbType.Int64).Value = divEquivId;

            bool enableDividendProcessingNextgen = _featureRepository.IsFeatureEnabled(FeatureCode.EnableDividendProcessingNextgen, companyId).Enabled;
            bool enableResidualCarryForward = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
               .Select(x => x.ENABLERESIDUALCARRYFORWARD).FirstOrDefault() == Y;

            if (enableDividendProcessingNextgen && enableResidualCarryForward)
            {
                deuVestingScheduleDetails.CurrentResidual = deuEntity?.RESIDUALAMOUNT;
                deuVestingScheduleDetails.PreviousResidual = deuEntity?.PREVIOUSRESIDUALAMOUNT;
            }

            var parameters = new[] { p1 };
            deuVestingScheduleDetails.Vested =
                context.Database
                    .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_VESTED_PER_SCHEDULE(:divequivalentsid, sysdate) FROM DUAL", parameters).FirstOrDefault()
                - context.Database
                    .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid,sysdate,'CANP,CANT') FROM DUAL", parameters).FirstOrDefault()
                + context.Database
                    .SqlQuery<decimal>("SELECT PKG_EMS_DEU.get_sharesIncremental_deu(:divequivalentsid, sysdate) FROM DUAL", parameters).FirstOrDefault();

            deuVestingScheduleDetails.Unvested =
                context.Database
                    .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_UNVSTED_PER_SCHEDULE(:divequivalentsid, sysdate) FROM DUAL", parameters).FirstOrDefault() -
                context.Database
                    .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid, sysdate, 'T') FROM DUAL", parameters).FirstOrDefault();

            deuVestingScheduleDetails.Unvested = deuVestingScheduleDetails.Unvested > 0 ? deuVestingScheduleDetails.Unvested : 0;

            //To handle minus value cases when zero shares are vested but some shares are cancelled then it shows as minus value
            deuVestingScheduleDetails.Vested = deuVestingScheduleDetails.Vested > 0 ? deuVestingScheduleDetails.Vested : 0;

            //total cash + interest where vest date <= asofdate (we do not back out cancellations)
            deuVestingScheduleDetails.EarnedCash =
                context.Database
                    .SqlQuery<decimal>(
                        "SELECT PKG_EMS_DEU.F_EMS_DEU_VESTEDCASH_PER_SCHED(:divequivalentsid, sysdate) FROM DUAL",
                        parameters).FirstOrDefault();

            //total cash + interest where vest date > asofdate (we do not back out cancellations)
            deuVestingScheduleDetails.UnearnedCash =
                context.Database
                    .SqlQuery<decimal>(
                        "SELECT PKG_EMS_DEU.F_EMS_DEU_UNVSTEDCASH_PER_SCHD(:divequivalentsid, sysdate) FROM DUAL",
                        parameters).FirstOrDefault();

            deuVestingScheduleDetails.CancelledShares = context.Database
                .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_CANCELLED(:divequivalentsid, sysdate) FROM DUAL",
                    parameters).FirstOrDefault();

            deuVestingScheduleDetails.CancelledCashPlusInterest =
                context.Database
                        .SqlQuery<decimal>("SELECT PKG_EMS_DEU.F_EMS_DEU_CASH_CANCELLED(:divequivalentsid, sysdate) FROM DUAL",
                        parameters).FirstOrDefault();

            deuVestingScheduleDetails.DeuPecision =
                (int)(context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(x => x.DEUPRECISION)
                          .FirstOrDefault() ?? 2);

            deuVestingScheduleDetails.DEVestingSegments = GetDEVestingSegments(divEquivId,
                deuVestingScheduleDetails.VestingScheduleAsOfDates[0]);

            deuVestingScheduleDetails.IncrementalCash = deuVestingScheduleDetails.DEVestingSegments.Sum(_ => _.IncrementalCash);
            deuVestingScheduleDetails.CancelledCashPlusInterest += deuVestingScheduleDetails.DEVestingSegments.Sum(_ => _.CancelledCash);

            deuVestingScheduleDetails.IsScheduleEditable =
                deuVestingScheduleDetails.DEVestingSegments.Any(x => x.IsShareEditable);

            return deuVestingScheduleDetails;
        }

        [Trace]
        public List<DEVestingSegment> GetDEVestingSegments(int divEquivId, DateTime asOfDate)
        {
            var segmentGrp = from vss in context.BS__EMS_VESTING_SCHED_SEGMENTS
                             from de in context.EMS_DIV_EQUIVALENTS
                             where vss.VESTINGSCHEDULEID == de.VESTINGSCHEDULEID && de.DIVEQUIVALENTSID == divEquivId && vss.ASOFDATE == asOfDate && de.ISINPREVIEW == "N"
                             select new
                             {
                                 vss.SEGMENTID,
                                 vss.SHARESVESTED,
                                 vss.CASHDEU,
                                 vss.CASHDEUINTEREST,
                                 vss.VESTDATE,
                                 de.RSAWARDID,
                                 vss.PERFORMANCEFACTOR
                             };

            var entities = (
                from schedule in segmentGrp
                select new
                {
                    schedule.SEGMENTID,
                    schedule.SHARESVESTED,
                    schedule.CASHDEU,
                    schedule.CASHDEUINTEREST,
                    schedule.VESTDATE,
                    schedule.RSAWARDID,
                    schedule.PERFORMANCEFACTOR,
                    HasTaxableEvents = (
                            from te in context.EMS_RS_TAXABLE_EVENTS
                            where te.RSAWARDID == schedule.RSAWARDID
                                  && te.EVENTSCHEDULEDDATE == schedule.VESTDATE
                                  && (te.RSTAXEVENTTYPECODE != "DEUVestNotRel" || te.DIVEQUIVALENTSID == divEquivId)
                            select te)
                        .Any(),
                }).OrderBy(schedule => schedule.VESTDATE).ToList();

            var devestingSegments = new List<DEVestingSegment>();

            foreach (var entity in entities)
            {
                var performanceFactorCash = _awardRepository.GetPerformanceFactorCash(entity.PERFORMANCEFACTOR, entity.CASHDEU);

                var devestingSegment = new DEVestingSegment
                {
                    Seg = entity.SEGMENTID,
                    Shares = entity.SHARESVESTED ?? 0,
                    CashDeu = entity.CASHDEU,
                    CashDeuInterest = entity.CASHDEUINTEREST,
                    Frequency = "Once at End",
                    VestDate = entity.VESTDATE.Value,
                    IsShareEditable = !entity.HasTaxableEvents,
                    CancelledCash = performanceFactorCash.CancelledCash,
                    IncrementalCash = performanceFactorCash.IncrementalCash
                };

                devestingSegments.Add(devestingSegment);
            }

            return devestingSegments;
        }

        /// <summary>
        /// get all deu's and de vesting schedules considering the historical cancellation.
        /// </summary>
        /// <param name="awardId"></param>
        /// <param name="asOfDate"></param>
        /// <returns></returns>
        [Trace]
        public List<DeuCancellation> GetDeuDetailsForCancellations(int awardId, DateTime asOfDate, int companyId)
        {
            var deus = new List<DeuCancellation>();

            var entities = context.EMS_DIV_EQUIVALENTS
                .Where(a => a.RSAWARDID == awardId &&
                            a.EMS_RS_AWARD.COMPANYID == companyId && a.ISINPREVIEW == "N" &&
                            (a.EMS_DIV_EQUIV_PAYMENT.DIVEQUIV == "S" || a.EMS_DIV_EQUIV_PAYMENT.DIVEQUIV == "A"))
                .Select(a => new
                {
                    Id = a.DIVEQUIVALENTSID,
                    RecordDate = a.DIVDATE,
                    DividendEquivalentUnits = a.NRSHARES,
                    SequenceNumber = a.DESEQUENCENUMBER,
                    Cancellations = a.EMS_DEU_CANCELLATION
                }).ToList();

            entities.ForEach(a =>
            {
                var deu = new DeuCancellation
                {
                    Id = a.Id.ToInt(),
                    RecordDate = a.RecordDate ?? DateTime.Now,
                    DividendEquivalentUnits = a.DividendEquivalentUnits ?? 0,
                    SequenceNumber = a.SequenceNumber
                };

                var segments = GetDEVestingSegments(deu.Id, asOfDate);

                segments.OrderBy(segment => segment.Seg).ToList().ForEach(segment =>
                {
                    var seg = new CancellationSegment
                    {
                        SegmentNumber = segment.Seg.ToInt(),
                        Shares = segment.Shares,
                        CashDeu = segment.CashDeu,
                        CashDeuInterest = segment.CashDeuInterest,
                        VestDate = segment.VestDate
                    };
                    deu.VestingSegments.Add(seg);
                });

                if (a.Cancellations.Count > 0)
                {
                    if (deu.VestingSegments.Count == 1)
                    {
                        deu.VestingSegments[0].CancelledShares = a.Cancellations.Sum(c => c.SHARESCANCELLED);
                        deu.VestingSegments[0].CancelledCash = a.Cancellations.Sum(c => c.CASHDEUCANCELLED);
                        deu.VestingSegments[0].CancelledCashInterest = a.Cancellations.Sum(c => c.DEUINTERESTCANCELLED);
                    }
                    else
                    {
                        for (int i = 0; i < deu.VestingSegments.Count; i++)
                        {
                            decimal cancelledShares;
                            decimal cancelledCash;
                            decimal cancelledCashInterest;
                            if (i == 0 && i + 1 <= deu.VestingSegments.Count)
                            {
                                cancelledShares = a.Cancellations.Where(c => c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.SHARESCANCELLED);
                                cancelledCash = a.Cancellations.Where(c => c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.CASHDEUCANCELLED);
                                cancelledCashInterest = a.Cancellations.Where(c => c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.DEUINTERESTCANCELLED);
                            }
                            else if (i > 0 && i + 1 < deu.VestingSegments.Count)
                            {
                                cancelledShares = a.Cancellations
                                    .Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE &&
                                                c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.SHARESCANCELLED);
                                cancelledCash = a.Cancellations
                                    .Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE &&
                                                c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.CASHDEUCANCELLED);
                                cancelledCashInterest = a.Cancellations
                                    .Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE &&
                                                c.VESTDATE < deu.VestingSegments[i + 1].VestDate)
                                    .Sum(c => c.DEUINTERESTCANCELLED);
                            }
                            else
                            {
                                cancelledShares = a.Cancellations.Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE)
                                    .Sum(c => c.SHARESCANCELLED);
                                cancelledCash = a.Cancellations.Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE)
                                    .Sum(c => c.CASHDEUCANCELLED);
                                cancelledCashInterest = a.Cancellations.Where(c => deu.VestingSegments[i].VestDate <= c.VESTDATE)
                                    .Sum(c => c.DEUINTERESTCANCELLED);
                            }

                            deu.VestingSegments[i].CancelledShares = cancelledShares;
                            deu.VestingSegments[i].CancelledCash = cancelledCash;
                            deu.VestingSegments[i].CancelledCashInterest = cancelledCashInterest;

                        }
                    }
                }

                deus.Add(deu);
            });

            return deus;
        }

        [Trace]
        public ISaveResult UpdateDeVestingScheduleSegments(int divEquivId, DateTime asOfDate, List<DEVestingSegment> deVestingSegments)
        {
            var result = new SaveResult();

            // get vesting schedule id
            var vsId = context.EMS_DIV_EQUIVALENTS.Where(x => x.DIVEQUIVALENTSID == divEquivId && x.ISINPREVIEW == "N").Select(x => x.VESTINGSCHEDULEID).FirstOrDefault();
            if (vsId == null)
            {
                result.Errors.Add("There was an error saving deu schedule. Cannot locate dividend equivalent. Please refresh grant details and try again.");
                Log.Error("There was an error saving deu schedule. Cannot locate dividend equivalent. Please refresh grant details and try again.");
                return result;
            }

            var totalShares = deVestingSegments.Sum(x => x.Shares);

            using (var trans = context.Database.BeginTransaction())
            {

                var segments = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(a => a.VESTINGSCHEDULEID == vsId).ToList();
                if (segments.Any())
                {
                    segments.ForEach(segment =>
                    {
                        var seg = deVestingSegments.FirstOrDefault(a => a.Seg == segment.SEGMENTID);
                        if (seg != null)
                        {
                            segment.SHARESVESTED = seg.Shares;
                            segment.PERCENTVESTED = totalShares == 0 ? 0 : (double)(seg.Shares / totalShares * 100);
                            segment.CASHDEU = (decimal)seg.CashDeu;
                        }
                    });
                }

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    result.Errors.Add("There was an error saving deu schedule.");
                    Log.Error(ex, "There was an error saving deu schedule.");
                    return result;
                }
            }
            return result;
        }

        [Trace]
        private SaveResult CreateSecurityDividendSet(Dividend dividend, int userId)
        {
            var result = new SaveResult();
            var awardTranslator = new AwardEnumTranslator();
            var planEnumTranslator = new PlanEnumTranslator();
            var dividendTranslator = new DividendEnumTranslator();

            if (context.Database.Connection.State != ConnectionState.Open) context.Database.Connection.Open();
            var entity = new EMS_DIVIDEND();
            context.EMS_DIVIDENDS.Add(entity);
            var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_DIVIDEND.NEXTVAL FROM DUAL").FirstOrDefault();
            entity.DIVIDENDID = key;
            entity.SECURITYID = dividend.SecurityId;
            entity.DIVIDENDDATE = dividend.RecordDate.Date;
            if (dividend.CalculationMethod == CalculationMethod.CashPerShare)
            {
                entity.CASHPERSHARE = dividend.PaymentAmountPerUnit;
            }
            else
            {
                entity.DIVIDENDRATE = dividend.PaymentAmountPerUnit;
            }
            entity.LASTMODUSERID = userId;
            entity.DIVIDENDISSUEDATE = dividend.PaymentDate?.Date;
            entity.DECLARATIONDATE = dividend.DeclarationDate.Date;
            entity.DIVIDENDTYPE = awardTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);
            entity.MARKETPRICE = dividend.FmvForRecordDate;
            entity.DIVIDENDIDENTIFIER = dividend.Identifier;
            entity.DIVIDENDROUNDINGRULE = planEnumTranslator.TranslateRoundingRule(dividend.DividendRoundingRule, "EMS_ROUNDING");
            entity.AWARDORSECURITY = dividendTranslator.TranslateDividendAppliesTo(dividend.AppliesTo);
            entity.ISINPREVIEW = dividend.IsSavePreview != null && (bool)dividend.IsSavePreview ? Y : N;
            entity.TAXABLECOMPFMV = dividend.TaxableCompFMV;
            try
            {
                result.CreatedIds.Add(key.ToInt());
                result.RecordsChanged = context.SaveChanges();
                dividend.Id = key.ToInt();
                foreach (var trans in dividend.Transactions)
                {
                    CreateDividendTransaction(trans, dividend, userId, dividend.IsSavePreview != null && (bool)dividend.IsSavePreview);
                    result.RecordsChanged++;
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error creating dividend");
                result.Errors.Add("Error creating dividend.");
            }

            return result;
        }

        [Trace]
        private SaveResult CreatePaymentSet(DEU dividend, AwardType awardType, RoundingRule roundingRule, int userId)
        {
            var result = new SaveResult();
            var awardTranslator = new AwardEnumTranslator();
            var planIdParam = new OracleParameter("InPlanId", OracleDbType.Int64).Value = dividend.StockOptionPlanId;
            var taxEventTypeCode = new OracleParameter("InRSTaxEventTypeCode", OracleDbType.Varchar2).Value = awardTranslator.TranslateAwardType(awardType, "EMS_RS_AWARD");
            var parameters = new[] { planIdParam, taxEventTypeCode };
            var vestingMethod =
                context.Database.SqlQuery<string>(
                    "select PKG_EMS_GET_TAXABLE_EVENTS.GET_DE_Vesting_Method(:InPlanID, :InRSTaxEventTypeCode) from dual",
                    parameters).FirstOrDefault();

            var dividendCreated = false;
            var isinPreview = dividend.IsSavePreview != null && (bool)dividend.IsSavePreview;
            foreach (var transaction in dividend.Transactions)
            {
                try
                {
                    if (transaction.RestrictedStockTypeCode ==
                        awardTranslator.TranslateAwardType(awardType, "BS__EMS_AWARD") && transaction.StockOptionPlanId == dividend.StockOptionPlanId)
                    {
                        if (!dividendCreated)
                        {
                            var entity = new EMS_DIV_EQUIV_PAYMENT();
                            var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_DIV_EQUIV_PAYMENT.NEXTVAL FROM DUAL").FirstOrDefault();
                            result.CreatedIds.Add(key.ToInt());
                            dividend.Id = key.ToInt();
                            entity.DIVEQUIVPAYMENTID = key.ToInt();
                            entity.STOCKOPTIONPLANID = dividend.StockOptionPlanId.ToInt();
                            if (dividend.GrantType != null && dividend.GrantType != AwardType.ALL)
                                entity.RESTRICTEDSTOCKTYPECODE = awardTranslator.TranslateAwardType(dividend.GrantType.Value,
                                    "EMS_RS_AWARD");
                            else
                            {
                                entity.RESTRICTEDSTOCKTYPECODE = awardTranslator.TranslateAwardType(awardType, "EMS_RS_AWARD");
                            }
                            entity.ISINPREVIEW = isinPreview ? "Y" : "N";
                            entity.DIVDATE = dividend.RecordDate.Date;
                            entity.DIVEQUIV = awardTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);
                            entity.PAYMENTDATE = dividend.PaymentDate?.Date;
                            entity.DIVEQUIVALENTIDENTIFIER = dividend.Identifier;
                            entity.DEVESTINGMETHOD = vestingMethod;
                            if (dividend.PaymentMethod == DividendEquivalentType.Cash || dividend.PaymentMethod == DividendEquivalentType.CashAccrued)
                            {
                                entity.CASHPAYMENTRATE = dividend.PaymentAmountPerUnit;
                                entity.INTERESTRATE = dividend.InterestRate;
                                entity.FREQUENCY = dividend.Frequency;
                                entity.ACCRUALDAYS = dividend.AccrualDays;
                            }
                            else if (dividend.PaymentMethod == DividendEquivalentType.Stock)
                            {
                                entity.SHAREPAYMENTRATE = dividend.PaymentAmountPerUnit;
                                entity.FMV = dividend.FmvForRecordDate;
                            }
                            context.EMS_DIV_EQUIV_PAYMENTS.Add(entity);
                            result.RecordsChanged += context.SaveChanges();
                            dividendCreated = true;
                        }
                        var newDeuKey = CreateDividendEquivalentTransaction(transaction, dividend, userId);
                        result.RecordsChanged += context.SaveChanges();
                        if (newDeuKey == 0)
                        {
                            result.Errors.Add("There was an error trying to create deu.");
                            return result;
                        }
                        else if (!isinPreview && transaction.ResidualShare > 0 && !string.IsNullOrWhiteSpace(transaction.ResidualAdjustedDIVEQSIDSREF))
                        {
                            // Split the ResidualAdjustedDIVEQSIDSREF string and convert to a list of decimals
                            var residualAdjustedDIVEQSIDS = transaction.ResidualAdjustedDIVEQSIDSREF
                                .Split(',')
                                .Select(decimal.Parse)
                                .ToList();

                            // Update the residual reference for matching records
                            var matchingRecords = context.EMS_DIV_EQUIVALENTS
                                .Where(x => residualAdjustedDIVEQSIDS.Contains(x.DIVEQUIVALENTSID))
                                .ToList();

                            // Update the ResidualAdjustedDIVEQSID for each matching record
                            foreach (var record in matchingRecords)
                            {
                                record.RESIDUALADJUSTEDDIVEQSID = newDeuKey;
                            }

                            // Save changes to the context
                            result.RecordsChanged += context.SaveChanges();
                        }

                        if (!isinPreview)
                        {
                            var p1 = new OracleParameter("InDEUID", OracleDbType.Int32).Value = newDeuKey;
                            var p2 = new OracleParameter("InUserID", OracleDbType.Int32).Value = userId;
                            var deuParameters = new[] { p1, p2 };
                            context.Database.ExecuteSqlCommand(
                                "BEGIN PKG_EMS_DEU.SP_NEW_CREATE_DEU_VST_SCHEDULE(InDEUID => :InDEUID, InUserID => :InUserID); END;", deuParameters);

                            context.Database.ExecuteSqlCommand(
                                "BEGIN PKG_EMS_DEU.SP_EMS_UpdateDEU_banking(InDEUID => :InDEUID, InUserID => :InUserID); END;", deuParameters);
                        }
                    }
                }
                catch (Exception e)
                {
                    // not catching exception for now, as SP_EMS_UpdateDEU_banking is throwing an unknown error that legacy has. 
                    // Should fix legacy and the stored procedure.
                    //result.Errors.Add("There was an error trying to create deu.");

                    Log.Error(e, "There was an error trying to create DEU");
                }
            }

            return result;
        }


        [Trace]
        private SaveResult CreateDividendSet(Dividend dividend, AwardType awardType, int userId)
        {
            var result = new SaveResult();
            var awardTranslator = new AwardEnumTranslator();
            var planEnumTranslator = new PlanEnumTranslator();
            var dividendTranslator = new DividendEnumTranslator();
            try
            {
                var dividendCreated = false;
                foreach (var trans in dividend.Transactions)
                {
                    if (trans.RestrictedStockTypeCode ==
                        awardTranslator.TranslateAwardType(awardType, "BS__EMS_AWARD") && dividend.StockOptionPlanId == trans.StockOptionPlanId)
                    {
                        if (!dividendCreated)
                        {
                            var entity = new EMS_DIVIDEND();
                            int securityId;
                            context.EMS_DIVIDENDS.Add(entity);
                            var key =
                                context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_DIVIDEND.NEXTVAL FROM DUAL").FirstOrDefault();
                            if (dividend.SecurityId == 0)
                            {
                                securityId =
                                    context.BS__EMS_STOCK_OPTION_PLANS.Where(
                                        x => x.STOCKOPTIONPLANID == dividend.StockOptionPlanId)
                                        .Select(x => x.SECURITYID).FirstOrDefault()
                                        .ToInt();
                            }
                            else
                            {
                                securityId = dividend.SecurityId;
                            }
                            entity.DIVIDENDID = key;
                            entity.SECURITYID = securityId;
                            entity.DIVIDENDDATE = dividend.RecordDate.Date;
                            if (dividend.CalculationMethod == CalculationMethod.CashPerShare)
                            {
                                entity.CASHPERSHARE = dividend.PaymentAmountPerUnit;
                            }
                            else
                            {
                                entity.DIVIDENDRATE = dividend.PaymentAmountPerUnit;
                            }
                            entity.LASTMODUSERID = userId;
                            entity.DIVIDENDISSUEDATE = dividend.PaymentDate?.Date;
                            entity.DECLARATIONDATE = dividend.DeclarationDate.Date;
                            entity.DIVIDENDTYPE = awardTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);
                            entity.MARKETPRICE = dividend.FmvForRecordDate;
                            entity.DIVIDENDIDENTIFIER = dividend.Identifier;
                            entity.DIVIDENDROUNDINGRULE = planEnumTranslator.TranslateRoundingRule(
                                dividend.DividendRoundingRule,
                                "EMS_ROUNDING");
                            entity.STOCKOPTIONPLANID = dividend.StockOptionPlanId;
                            entity.RESTRICTEDSTOCKTYPECODE = awardTranslator.TranslateAwardType(awardType, "EMS_RS_AWARD");
                            entity.AWARDORSECURITY = dividendTranslator.TranslateDividendAppliesTo(dividend.AppliesTo);
                            entity.TAXABLECOMPFMV = dividend.TaxableCompFMV;
                            entity.ISINPREVIEW = dividend.IsSavePreview != null && (bool)dividend.IsSavePreview ? Y : N;

                            dividend.Id = key.ToInt();
                            result.RecordsChanged += context.SaveChanges();
                            dividendCreated = true;
                        }
                        CreateDividendTransaction(trans, dividend, userId, dividend.IsSavePreview != null && (bool)dividend.IsSavePreview);
                        result.RecordsChanged = context.SaveChanges();

                    }
                }
            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to save dividend.");
            }
            return result;
        }

        [Trace]
        private void CreateDividendTransaction(DividendTransaction transactions, Dividend dividend, int userId, bool InPreview)
        {
            var dividendTranslator = new DividendEnumTranslator();
            var dividendTransactionId =
                context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_DIVIDEND_TRANSACT.NEXTVAL FROM DUAL")
                    .FirstOrDefault()
                    .ToInt();
            var divTransactionParam = new OracleParameter("InDivTransactID", OracleDbType.Int64).Value = dividendTransactionId;
            var dividendIdParam = new OracleParameter("InDivID", OracleDbType.Int64).Value = dividend.Id;
            var rsAwardIdParam = new OracleParameter("InRSAwardID", OracleDbType.Int64).Value = transactions.AwardId.ToDecimal();
            var equityHolderIdParam = new OracleParameter("InEquityholderID", OracleDbType.Int64).Value = transactions.EquityHolderId;
            var sharesHeldParam = new OracleParameter("InSharesHeld", OracleDbType.Decimal).Value = transactions.SharesHeld;
            var vestedParam = new OracleParameter("InVested", OracleDbType.Decimal).Value = transactions.VestedUnits;
            var unvestedParam = new OracleParameter("InUnvested", OracleDbType.Decimal).Value = transactions.UnvestedUnits;
            var marketPriceParam = new OracleParameter("InMarketPrice", OracleDbType.Decimal).Value = dividend.FmvForRecordDate;
            var calcMethodParam = new OracleParameter("InCalcMethod", OracleDbType.Varchar2).Value = dividendTranslator.TranslateCalculationMethod(dividend.CalculationMethod);
            var userIdParam = new OracleParameter("InUserID", OracleDbType.Int64).Value = userId;
            var inPreview = new OracleParameter("InPreview", OracleDbType.Boolean).Value = InPreview;
            var parameters = new[]
            {
                divTransactionParam, dividendIdParam, rsAwardIdParam, equityHolderIdParam, sharesHeldParam, vestedParam,
                unvestedParam, marketPriceParam, calcMethodParam, userIdParam, inPreview
            };
            context.Database.ExecuteSqlCommand(
                "BEGIN PKG_EMS_DIVIDEND.SP_Create_Dividend_Transaction(InDivTransactID => :InDivTransactID," +
                                                                        " InDivID => :InDivID," +
                                                                        "InRSAwardID => :InRSAwardID," +
                                                                        "InEquityholderID => :InEquityholderID," +
                                                                        "InSharesHeld => :InSharesHeld," +
                                                                        "InVested => :InVested," +
                                                                        "InUnvested => :InUnvested," +
                                                                        "InMarketPrice => :InMarketPrice," +
                                                                        "InCalcMethod => :InCalcMethod," +
                                                                        "InUserID => :InUserID," +
                                                                        "InPreview => :InPreview); END;", parameters);
        }

        [Trace]
        private int CreateDividendEquivalentTransaction(DividendTransaction transaction, DEU dividend, int userId)
        {
            var entity = new EMS_DIV_EQUIVALENTS();
            var awardEntity =
                context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == transaction.AwardId.Value)
                    .Select(x => new
                    {
                        x.COMPANYID,
                    })
                    .FirstOrDefault();
            var deuPrecision =
                context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == awardEntity.COMPANYID)
                    .Select(x => x.DEUPRECISION)
                    .FirstOrDefault();
            var key = context.Database.SqlQuery<Int32>("SELECT SEQ_DIVEQUIVALENTSID.NEXTVAL FROM DUAL").FirstOrDefault();
            var planIdParam = new OracleParameter("STOCKOPTIONPLANID", OracleDbType.Int64).Value = dividend.StockOptionPlanId;
            var nrSharesValueParam =
                new OracleParameter("VALUE", OracleDbType.Decimal).Value =
                    (transaction.UnvestedUnits * dividend.PaymentAmountPerUnit / dividend.FmvForRecordDate) * (decimal)Math.Pow(10, deuPrecision.ToDouble());
            var precisionParam = new OracleParameter("DEUPrecision", OracleDbType.Decimal).Value = deuPrecision;
            var nrSharesParams = new[]
            {
                planIdParam, nrSharesValueParam, precisionParam
            };
            context.EMS_DIV_EQUIVALENTS.Add(entity);
            entity.RSAWARDID = transaction.AwardId.ToDecimal();
            entity.DIVEQUIVALENTSID = key.ToInt();
            entity.DIVEQUIVPAYMENTID = dividend.Id;
            entity.PREVIOUSRESIDUALAMOUNT = transaction.PreviousResidualAmount;
            entity.RESIDUALAMOUNT = transaction.CurrentResidualAmount;
            entity.RESIDUALSHARE = transaction.ResidualShare;
            entity.RESIDUALADJUSTEDDIVEQSID = transaction.ResidualAdjustedDIVEQSID;
            entity.ISINPREVIEW = dividend.IsSavePreview != null && (bool)dividend.IsSavePreview ? Y : N;
            if (dividend.PaymentMethod == DividendEquivalentType.Cash || dividend.PaymentMethod == DividendEquivalentType.CashAccrued)
            {
                entity.NRSHARES = 0;
                entity.DECANCELLED = "N/A";
            }
            else
            {
                entity.NRSHARES =
                    context.Database.SqlQuery<Decimal>(
                        "select F_EMS_ROUND_VALUE(:STOCKOPTIONPLANID, 7, :VALUE)/ power(10, :DEUPrecision) from dual",
                        nrSharesParams).FirstOrDefault() + transaction.ResidualShare;
                entity.DECANCELLED = "No";
            }
            entity.DIVIDEND = transaction.SharesHeld * dividend.PaymentAmountPerUnit;
            entity.DIVDATE = dividend.RecordDate;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.CALCULATIONDATE = DateTime.Now;
            entity.CALCULATIONUSERID = userId;
            entity.UNVESTEDUNITS = transaction.SharesHeld;
            var maxSeqNumber =
                context.EMS_DIV_EQUIVALENTS.Where(x => x.EMS_RS_AWARD.COMPANYID == awardEntity.COMPANYID)
                    .Max(x => x.DESEQUENCENUMBER);
            entity.DESEQUENCENUMBER = maxSeqNumber == null ? 1 : maxSeqNumber + 1;
            return key;
        }

        [Trace]
        public List<DividendTransaction> CreateDividendPreview(Dividend dividend, int companyId, int userId = 0)
        {
            var transactions = new List<DividendTransaction>();
            using (var conn = context.Database.Connection as OracleConnection)
            {
                if (conn != null)
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    var companyIdParam = new OracleParameter("in_companyid", OracleDbType.Int32).Value = companyId;
                    var asOfDateParam = new OracleParameter("in_asofdate", OracleDbType.Date).Value = dividend.RecordDate.Date;
                    if (dividend.AppliesTo == DividendAppliesTo.Grant)
                    {
                        var parameters = new[] { companyIdParam, asOfDateParam };
                        context.Database.ExecuteSqlCommand(
                            "BEGIN PKG_EMS_DIVIDEND.SP_EMS_RS_DIV_SHARESHELD(in_companyid => :in_companyid, in_asofdate => :in_asofdate); END;", parameters);
                        transactions = GetDividendAwardInfo(dividend, companyId, conn);
                    }
                    else if (dividend.AppliesTo == DividendAppliesTo.Security)
                    {
                        var securityIdParam = new OracleParameter("in_securityid", OracleDbType.Int32).Value = dividend.SecurityId;
                        var parameters = new[] { companyIdParam, asOfDateParam, securityIdParam };
                        context.Database.ExecuteSqlCommand(
                            "BEGIN PKG_EMS_DIVIDEND.SP_EMS_SEC_DIV_SHARESHELD(in_companyid => :in_companyid, in_asofdate => :in_asofdate, in_securityid => :in_securityid); END;",
                            parameters);
                        transactions = GetDividendSecurityInfo(dividend, companyId, conn);
                    }
                    transactions = FilterPreviews(transactions, userId, companyId).Result;
                }
            }
            return transactions;
        }

        [Trace]
        public List<DividendTransaction> CreateDividendEquivalentPreview(DEU dividend, int companyId, int userId = 0)
        {
            var transactions = new List<DividendTransaction>();
            using (var conn = context.Database.Connection as OracleConnection)
            {
                if (conn != null)
                {
                    if (conn.State != ConnectionState.Open) conn.Open();
                    var p1 = new OracleParameter("in_companyid", companyId);
                    var p2 = new OracleParameter("in_asofdate", dividend.RecordDate.Date);
                    var p3 = new OracleParameter("in_calconvested", !dividend.CalculateBothUnvestedAndVested && dividend.CalculateCashDivEquivOnVestedOnly ? 1 : 0);
                    var p4 = new OracleParameter("in_calconboth", dividend.CalculateBothUnvestedAndVested ? 1 : 0);
                    var p5 = new OracleParameter("in_grantbegindate", dividend.GrantBeginDate);
                    var p6 = new OracleParameter("in_grantenddate", dividend.GrantEndDate);
                    var parameters = new object[] { p1, p2, p3, p4, p5, p6 };

                    var sql = @"
                                begin
                                  -- Call the procedure
                                  sp_ems_rs_diveq_unvested(in_companyid => :in_companyid,
                                                       in_asofdate => :in_asofdate,
                                                       in_calconvested => :in_calconvested,
                                                       in_calconboth => :in_calconboth,
                                                       in_grantbegindate => :in_grantbegindate,
                                                       in_grantenddate => :in_grantenddate);
                                end;";

                    context.Database.ExecuteSqlCommand(sql, parameters);
                    transactions = GetDividendEquivalentInfo(dividend, companyId, conn);
                    transactions = FilterPreviews(transactions, userId, companyId).Result;
                }
            }
            return transactions;
        }

        [Trace]
        public ISaveResult DeleteDividendAndDeuTransactionPreview(int id, bool isDeu)
        {
            var result = new SaveResult();
            try
            {
                if (isDeu)
                    RemoveDeuTransaction(result, id, Y);
                else
                    RemoveDividendTransaction(id);

                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception)
            {
                result.Errors.Add("There was an error trying to delete dividend transaction(s).");
            }
            return result;
        }

        [Trace]
        private List<DividendTransaction> GetDividendAwardInfo(Dividend dividend, int companyId, OracleConnection conn)
        {
            var transactions = new List<DividendTransaction>();
            var awardTranslator = new AwardEnumTranslator();
            var dividendTranslator = new DividendEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var multiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var awardIds = new List<decimal>();
            if (dividend.IsPreviewDetail.HasValue)
            {
                awardIds = (from e in context.EMS_DIVIDENDS
                            join p in context.EMS_DIVIDEND_TRANSACTS
                            on e.DIVIDENDID equals p.DIVIDENDID
                            where p.DIVIDENDID == dividend.Id
                            select p.AWARDID).ToList();
            }
            var cmd = new StringBuilder();
            cmd.Append(" select NAME, rsawardid, STOCKOPTIONPLANNAME, SECURITYCURRENCY, STOCKOPTIONPLANID, RSTYPECODE, RESTRICTEDSTOCKTYPECODE, EQUITYHOLDERID, ");
            cmd.Append(" AWARDNUMBER, awarddate, PAYMENTDATE, CALCPRICE, to_char(CALCPRICE, '9,990.000000') as CALCPRICEFORMATTED, SHARESHELD, UNVESTEDUNITS, vestedunits, TOTALPAYMENT, SHARESPAID from  ");
            cmd.Append(" ( select F_EMS_EQUITYHOLDER_NAME(r.equityholderid,'F') AS NAME,  ");
            cmd.Append(" r.rsawardid, ");
            cmd.Append(" pl.STOCKOPTIONPLANNAME, ");
            cmd.Append(" se.STOCKEXCHANGECURRENCY as SECURITYCURRENCY, ");
            cmd.Append(" r.STOCKOPTIONPLANID, ");
            cmd.Append(" decode(r.restrictedstocktypecode, 'U', 'RSU', 'A', 'RSA', 'P', 'RSP', r.restrictedstocktypecode) RSTYPECODE, ");
            cmd.Append(" r.RESTRICTEDSTOCKTYPECODE, ");
            cmd.Append(" r.awardnumber as AWARDNUMBER, ");
            cmd.Append(" r.awarddate, r.EQUITYHOLDERID, ");
            cmd.Append(" :PAYMENTDATE as PAYMENTDATE, ");
            cmd.Append(" u.UNVESTEDUNITS, u.vestedunits, ");
            cmd.Append(" decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', nvl(r.purchaseprice,0)) as CALCPRICE, ");
            cmd.Append(" u.UNVESTEDUNITS + u.vestedunits as SHARESHELD, ");
            cmd.Append(" to_char(  ");
            cmd.Append("     PKG_EMS_DIVIDEND.F_GET_DIV_VALUE(u.UNVESTEDUNITS + u.vestedunits, :DIVEQUIV, :CALCMETHOD, :CASHPERSHARE, :RATE, decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', nvl(r.purchaseprice,0)), :ROUNDING ), ");
            if (dividend.IsPreviewDetail.HasValue)
                cmd.Append(" '9,999,999,990.000000') as TOTALPAYMENT, ");
            else
                cmd.Append(" '9,999,999,990.00') as TOTALPAYMENT, ");
            cmd.Append(" decode(:DIVEQUIV, 'C', '', 'S', PKG_EMS_DIVIDEND.F_GET_DIV_SHARES(u.UNVESTEDUNITS + u.vestedunits, ");
            cmd.Append("     :DIVEQUIV, :CALCMETHOD, :CASHPERSHARE, :RATE, decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', nvl(r.purchaseprice,0)), :ROUNDING)) as SHARESPAID ");
            cmd.Append(" from ems_rs_award r, BS__EMS_STOCK_OPTION_PLAN pl, EMS_TEMP_RS_DIVEQ_UNVESTED u, BS__EMS_SECURITIES se ");
            cmd.Append(" WHERE r.STOCKOPTIONPLANID = pl.STOCKOPTIONPLANID ");
            cmd.Append(" and pl.securityid = se.securityid ");
            cmd.Append(" and u.rsawardid = r.rsawardid ");
            cmd.Append(" and r.companyid = :COMPANYID");
            if (dividend.IsPreviewDetail.HasValue && awardIds != null && awardIds.Any())
            {
                var awardIdPlaceholders = string.Join(", ", awardIds.Select((_, index) => $":AWARDID{index}"));
                cmd.Append($" and r.rsawardid IN ({awardIdPlaceholders})");
            }

            if (dividend.RestrictedStockTypeCode != AwardType.ALL && dividend.RestrictedStockTypeCode != null)
            {
                if (dividend.RestrictedStockTypeCode.ToString() == "RSA")
                {
                    cmd.Append(" and r.restrictedstocktypecode = 'A' ");
                }
                else if (dividend.RestrictedStockTypeCode.ToString() == "RSP")
                {
                    cmd.Append(" and r.restrictedstocktypecode = 'P' ");
                }
                else
                {
                    cmd.Append(" and r.restrictedstocktypecode = 'PSS' ");
                }
            }
            if (dividend.RestrictedStockTypeCode == AwardType.ALL)
            {
                cmd.Append(" and r.restrictedstocktypecode in ('U', 'A', 'P', 'PSU', 'PSS') ");
            }
            if (dividend.StockOptionPlanId != 0)
            {
                cmd.Append(" and r.STOCKOPTIONPLANID = :PLANID ");
            }
            cmd.Append(" ) where SHARESHELD > 0 order by NAME, awarddate, RSTYPECODE, STOCKOPTIONPLANNAME ");
            using (var command = new OracleCommand(cmd.ToString(), conn))
            {
                command.BindByName = true;
                command.Parameters.Add("COMPANYID", OracleDbType.Varchar2).Value = companyId;
                command.Parameters.Add("PAYMENTDATE", OracleDbType.Date).Value = dividend.PaymentDate?.Date;

                command.Parameters.Add(":CALCPRICETYPE", OracleDbType.Decimal).Value = dividendTranslator.TranslateCalculationPrice(dividend.CalculationPrice).ToDecimal();
                if (dividend.CalculationMethod == CalculationMethod.CashPerShare &&
                dividend.PaymentMethod == DividendEquivalentType.Cash)
                {
                    command.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = DBNull.Value;
                }
                else
                {
                    if (dividend.CalculationPrice == CalculationPrice.UnderlyingSharesPurchasePrice)
                    {
                        command.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = DBNull.Value;
                    }
                    else
                    {
                        command.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = dividend.FmvForRecordDate;
                    }
                }
                command.Parameters.Add(":DIVEQUIV", OracleDbType.Char, 1).Value =
                    awardTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);

                command.Parameters.Add(":CALCMETHOD", OracleDbType.Char, 1).Value = dividendTranslator.TranslateCalculationMethod(dividend.CalculationMethod);

                if (dividend.RestrictedStockTypeCode != AwardType.ALL && dividend.RestrictedStockTypeCode != null)
                {
                    var awardType = awardTranslator.TranslateAwardType(dividend.RestrictedStockTypeCode.Value,
                        "EMS_AWARD_TYPE");
                    command.Parameters.Add("RSTYPE", OracleDbType.Varchar2).Value = awardType;
                }
                if (dividend.StockOptionPlanId != 0)
                {
                    command.Parameters.Add("PLANID", OracleDbType.Decimal).Value = dividend.StockOptionPlanId;
                }

                if (dividend.CalculationMethod == CalculationMethod.CashPerShare)
                {
                    command.Parameters.Add(":CASHPERSHARE", OracleDbType.Decimal).Value = dividend.PaymentAmountPerUnit;
                    command.Parameters.Add(":RATE", OracleDbType.Decimal).Value = DBNull.Value;
                }
                else
                {
                    command.Parameters.Add(":CASHPERSHARE", OracleDbType.Decimal).Value = DBNull.Value;
                    command.Parameters.Add(":RATE", OracleDbType.Decimal).Value = dividend.PaymentAmountPerUnit;
                }
                if (dividend.IsPreviewDetail.HasValue && awardIds != null && awardIds.Any())
                {
                    for (int i = 0; i < awardIds.Count; i++)
                    {
                        command.Parameters.Add(new OracleParameter($":AWARDID{i}", awardIds[i]));
                    }
                }
                command.Parameters.Add(":ROUNDING", OracleDbType.Varchar2).Value =
                    planTranslator.TranslateRoundingRule(dividend.DividendRoundingRule, "EMS_ROUNDING");
                using (var reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var trans = PopulateDividendTransactionsFromReader(reader, multiCurrencyEnabled);
                            // get equityholder code
                            var entity = context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERID == trans.EquityHolderId).Select(x => new
                            {
                                x.EQUITYHOLDERCODE
                            }).FirstOrDefault();
                            if (entity != null)
                            {
                                trans.EquityHolderCode = entity.EQUITYHOLDERCODE;
                            }

                            var awardEntity =
                            context.EMS_RS_AWARDS.Where(x => x.COMPANYID == companyId && x.RSAWARDID == trans.AwardId.Value)
                                .Select(x => new
                                {
                                    x.PERFAWARDTYPEID,
                                    x.PERFSCHEDULEID
                                }).FirstOrDefault();
                            if (awardEntity != null && awardEntity.PERFAWARDTYPEID.ToInt() != 0)
                            {
                                var autoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.COMPANYID == companyId && y.PERFSCHEDULEID == awardEntity.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == Y;
                                trans.RSTypeCode = _awardRepository.DetermineBankingOrMultiplier(awardEntity.PERFAWARDTYPEID.ToInt(), trans.RSTypeCode, autoGenerated);
                            }
                            transactions.Add(trans);
                        }
                    }
                }
            }
            return transactions;
        }

        [Trace]
        private List<DividendTransaction> GetDividendEquivalentInfo(DEU dividend, int companyId, OracleConnection conn)
        {
            var transactions = new List<DividendTransaction>();
            var awardTypeTranslator = new AwardEnumTranslator();
            var awardIdPlaceholders = "";
            var awardIds = new List<decimal>();
            if (dividend.IsPreviewDetail.HasValue)
            {
                awardIds = (from e in context.EMS_DIV_EQUIV_PAYMENTS
                            join p in context.EMS_DIV_EQUIVALENTS
                            on e.DIVEQUIVPAYMENTID equals p.DIVEQUIVPAYMENTID
                            where p.DIVEQUIVPAYMENTID == dividend.Id
                            select p.RSAWARDID).ToList();
                if (awardIds != null && awardIds.Any())
                {
                    awardIdPlaceholders = string.Join(", ", awardIds.Select((_, index) => $":AWARDID{index}"));
                }
            }
            var cmdText = GetDividendEquivalentInfoCommandText(dividend, awardIdPlaceholders, companyId);
            var multiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            using (var cmd = new OracleCommand(cmdText, conn))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add("PAYMENTDATE", OracleDbType.Date).Value = dividend.PaymentDate?.Date;
                if (dividend.PaymentMethod == DividendEquivalentType.Cash || dividend.PaymentMethod == DividendEquivalentType.CashAccrued)
                {
                    cmd.Parameters.Add("FMV", OracleDbType.Decimal).Value = DBNull.Value;
                }
                else
                {
                    cmd.Parameters.Add("FMV", OracleDbType.Decimal).Value = dividend.FmvForRecordDate;
                }
                cmd.Parameters.Add("PAYMENTRATE", OracleDbType.Decimal).Value = dividend.PaymentAmountPerUnit;
                cmd.Parameters.Add("RECORDDATE", OracleDbType.Date).Value = dividend.RecordDate.Date;
                cmd.Parameters.Add(":DIVEQUIV", OracleDbType.Char, 1).Value =
                    awardTypeTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);
                cmd.Parameters.Add("COMPANYID", OracleDbType.Decimal).Value = companyId;
                if (dividend.GrantType != AwardType.ALL)
                {
                    if (dividend.GrantType != null)
                    {
                        var awardType = awardTypeTranslator.TranslateAwardType(dividend.GrantType.Value,
                            "EMS_AWARD_TYPE");
                        cmd.Parameters.Add("RSTYPE", OracleDbType.Varchar2).Value = awardType;
                    }
                }

                if (dividend.StockOptionPlanId != 0)
                {
                    cmd.Parameters.Add("PLANID", OracleDbType.Decimal).Value = dividend.StockOptionPlanId;
                }
                if (dividend.GrantBeginDate.HasValue)
                {
                    cmd.Parameters.Add("AWARDBEGINDATE", OracleDbType.Date).Value = dividend.GrantBeginDate?.Date;

                }
                if (dividend.GrantEndDate.HasValue)
                {
                    cmd.Parameters.Add("AWARDENDDATE", OracleDbType.Date).Value = dividend.GrantEndDate?.Date;

                }
                if (dividend.AwardLabelsId.HasValue)
                {
                    cmd.Parameters.Add("AWARDLABELID", OracleDbType.Decimal).Value = dividend.AwardLabelsId;

                }

                if (dividend.IsPreviewDetail.HasValue && awardIds != null && awardIds.Any())
                {
                    for (int i = 0; i < awardIds.Count; i++)
                    {
                        cmd.Parameters.Add(new OracleParameter($":AWARDID{i}", awardIds[i]));
                    }
                }

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var trans = PopulateDivEquivalentTransactionsFromReader(reader, multiCurrencyEnabled);
                            // get equityholder code
                            var entity = context.EMS_EQUITYHOLDERS.Where(x => x.EQUITYHOLDERID == trans.EquityHolderId).Select(x => new
                            {
                                x.EQUITYHOLDERCODE
                            }).FirstOrDefault();
                            if (entity != null)
                            {
                                trans.EquityHolderCode = entity.EQUITYHOLDERCODE;
                            }
                            var awardEntity =
                                context.EMS_RS_AWARDS.Where(
                                    x => x.COMPANYID == companyId && x.RSAWARDID == trans.AwardId.Value)
                                    .Select(x => new { x.PERFAWARDTYPEID, x.PERFSCHEDULEID })
                                    .FirstOrDefault();
                            if (awardEntity != null && awardEntity.PERFAWARDTYPEID != 0)
                            {
                                var autoGenerated = context.EMS_PERF_SCHEDULES.Where(y => y.COMPANYID == companyId && y.PERFSCHEDULEID == awardEntity.PERFSCHEDULEID).Max(y => y.AUTOGENERATED) == Y;
                                trans.RSTypeCode = _awardRepository.DetermineBankingOrMultiplier(awardEntity.PERFAWARDTYPEID.ToInt(), trans.RSTypeCode, autoGenerated);
                                var awardDetails = context.EMS_RS_AWARDS.Where(x => x.RSAWARDID == trans.AwardId.Value).Select(x => new { x.PERFSCHEDULEID, x.RESTRICTEDSTOCKTYPECODE }).FirstOrDefault();
                                var isHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == awardDetails.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL);
                                if (trans.RSTypeCode == "PSUB" && isHybridModel == "Y")
                                {
                                    trans.RSTypeCode = "PSUH";
                                    trans.GrantType = "PSUH";
                                }
                            }
                            transactions.Add(trans);
                        }
                    }
                }
            }
            return transactions;
        }

        [Trace]
        private string GetDividendEquivalentInfoCommandText(DEU dividend, string awardIdPlaceholders, int companyId)
        {

            var calculateResidualAmount = CalculateResidualAmounts(companyId);

            var cmd = new StringBuilder();
            cmd.Append(" select currentResidualAmount, previousResidualAmount,NAME, rsawardid, STOCKOPTIONPLANNAME, SECURITYCURRENCY, STOCKOPTIONPLANID, RSTYPECODE, RESTRICTEDSTOCKTYPECODE, EQUITYHOLDERID,");
            cmd.Append(" AWARDNUMBER, awarddate, PAYMENTDATE, CALCPRICE, to_char(CALCPRICE, '9,990.000000') as CALCPRICEFORMATTED, SHARESHELD, UNVESTEDUNITS, vestedunits, TOTALPAYMENT, SHARESPAID, RESIDUALSHARE, RESIDUALADJUSTEDDIVEQSIDSREF from  ");
            
            if(calculateResidualAmount) 
                cmd.Append(" ( select pkg_ems_deu.F_EMS_DEU_CalculateCurrentResidualAmount(r.rsawardid, u.UNVESTEDUNITS, :PAYMENTRATE, :FMV) AS currentResidualAmount, pkg_ems_deu.F_EMS_DEU_GetPreviousResidualAmount(r.rsawardid) AS previousResidualAmount, F_EMS_EQUITYHOLDER_NAME(r.equityholderid,'F') AS NAME,  ");
            else 
                cmd.Append(" ( select 0 AS currentResidualAmount, 0 AS previousResidualAmount, F_EMS_EQUITYHOLDER_NAME(r.equityholderid,'F') AS NAME,  ");
            
            cmd.Append(" r.rsawardid, ");
            cmd.Append(" pl.STOCKOPTIONPLANNAME, ");
            cmd.Append(" se.STOCKEXCHANGECURRENCY as SECURITYCURRENCY, ");
            cmd.Append(" r.STOCKOPTIONPLANID, ");
            cmd.Append(" decode(r.restrictedstocktypecode, 'U', 'RSU', r.restrictedstocktypecode) RSTYPECODE, ");
            cmd.Append(" r.RESTRICTEDSTOCKTYPECODE, ");
            cmd.Append(" r.awardnumber as AWARDNUMBER, ");
            cmd.Append(" r.awarddate, r.EQUITYHOLDERID, ");
            cmd.Append(" :PAYMENTDATE as PAYMENTDATE, ");
            cmd.Append(" u.UNVESTEDUNITS, nvl(u.vestedunits, 0) vestedunits , ");
            cmd.Append(" :FMV as CALCPRICE, ");
            cmd.Append(" u.UNVESTEDUNITS as SHARESHELD, ");
            
            if (dividend.IsPreviewDetail.HasValue)
                cmd.Append(" to_char(u.UNVESTEDUNITS * :PAYMENTRATE, '9,999,999,990.000000') as TOTALPAYMENT, ");
            else
                cmd.Append(" to_char(u.UNVESTEDUNITS * :PAYMENTRATE, '9,999,999,990.00') as TOTALPAYMENT, ");
            
            if(calculateResidualAmount)
                cmd.Append(" pkg_ems_deu.F_EMS_DEU_CalculateResidualShare(r.rsawardid, u.UNVESTEDUNITS, :PAYMENTRATE, :FMV) AS RESIDUALSHARE, ");
            else
                cmd.Append(" 0 AS RESIDUALSHARE, ");

            if (calculateResidualAmount)
                cmd.Append(" (decode(:DIVEQUIV, 'A', null, 'C', '', 'S', F_EMS_ROUND_VALUE(r.STOCKOPTIONPLANID, 7, (u.UNVESTEDUNITS * :PAYMENTRATE / :FMV) * (power(10, c.DEUPrecision)) ) / power(10, c.DEUPrecision) ) + pkg_ems_deu.F_EMS_DEU_CalculateResidualShare(r.rsawardid, u.UNVESTEDUNITS, :PAYMENTRATE, :FMV)) as SHARESPAID, ");
            else
                cmd.Append(" (decode(:DIVEQUIV, 'A', null, 'C', '', 'S', F_EMS_ROUND_VALUE(r.STOCKOPTIONPLANID, 7, (u.UNVESTEDUNITS * :PAYMENTRATE / :FMV) * (power(10, c.DEUPrecision)) ) / power(10, c.DEUPrecision) ) ) as SHARESPAID, ");

            if (calculateResidualAmount)
                cmd.Append(" pkg_ems_deu.F_EMS_DEU_ListResidualAdjustedDivEqIds(r.rsawardid) AS RESIDUALADJUSTEDDIVEQSIDSREF ");
            else
                cmd.Append(" '' AS RESIDUALADJUSTEDDIVEQSIDSREF ");

            cmd.Append(" from ems_rs_award r, BS__EMS_STOCK_OPTION_PLAN pl, BS__EMS_SECURITIES se, EMS_TEMP_RS_DIVEQ_UNVESTED u, BS__EMS_COMPANY c ");
            cmd.Append(" where r.rsawardid not in ");
            cmd.Append("    (select E.rsawardid from EMS_DIV_EQUIVALENTS E, EMS_DIV_EQUIV_PAYMENT P ");
            cmd.Append("    where P.DIVDATE = :RECORDDATE ");
            cmd.Append("   and E.IsInPreview = 'N' and P.IsInPreview = 'N' ");
            cmd.Append("    and P.DIVEQUIV = :DIVEQUIV ");
            cmd.Append("    and E.DIVEQUIVPAYMENTID = P.DIVEQUIVPAYMENTID ");
            cmd.Append("    and P.RESTRICTEDSTOCKTYPECODE = r.RESTRICTEDSTOCKTYPECODE) ");
            cmd.Append(" and r.STOCKOPTIONPLANID = pl.STOCKOPTIONPLANID ");
            cmd.Append(" and pl.securityid = se.securityid ");
            cmd.Append(" and u.rsawardid = r.rsawardid ");
            cmd.Append(" and r.companyid = c.companyid ");
            cmd.Append(" and r.companyid = :COMPANYID ");
            if (dividend.IsPreviewDetail.HasValue)
            {
                cmd.Append($" and r.rsawardid IN ({awardIdPlaceholders})");
            }

            cmd.Append(dividend.GrantType == AwardType.ALL
                ? " and r.restrictedstocktypecode in ('U', 'A', 'P', 'PSU', 'PSS', 'CRSU') "
                : " and r.restrictedstocktypecode = :RSTYPE ");

            if (dividend.PaymentMethod == DividendEquivalentType.Cash)
            {
                cmd.Append(" and r.divequiv in ('C', 'E') ");
            }
            else if (dividend.PaymentMethod == DividendEquivalentType.Stock)
            {
                cmd.Append(" and r.divequiv in ('S', 'E') ");
            }

            if (dividend.StockOptionPlanId != 0)
            {
                cmd.Append(" and r.STOCKOPTIONPLANID = :PLANID ");
            }
            if (dividend.GrantBeginDate.HasValue)
            {
                cmd.Append(" and awarddate >= :awardbegindate ");
            }
            if (dividend.GrantEndDate.HasValue)
            {
                cmd.Append(" and awarddate <= :awardenddate ");
            }

            if (dividend.AwardLabelsId.HasValue)
            {
                cmd.Append(" and r.rsawardid in ");
                cmd.Append("(select b.grantorawardid from ems_award_label b ");
                cmd.Append("where b.grantorawardid = r.rsawardid and b.awardtype = 'R' and b.lookupid = :AwardLabelID) ");
            }
            cmd.Append(" ) where SHARESHELD > 0 order by NAME, awarddate, RSTYPECODE, STOCKOPTIONPLANNAME ");
            return cmd.ToString();
        }

        [Trace]
        private bool CalculateResidualAmounts(int companyId)
        {
            var enableResidualCarryForward = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId)
                .Select(x => new { x.ENABLERESIDUALCARRYFORWARD }).FirstOrDefault().ENABLERESIDUALCARRYFORWARD == "Y";
            return enableResidualCarryForward && _featureRepository.IsFeatureEnabled(FeatureCode.EnableDividendProcessingNextgen, companyId).Enabled;
        }


        [Trace]
        private List<DividendTransaction> GetDividendSecurityInfo(Dividend dividend, int companyId, OracleConnection conn)
        {
            var equityHolderIdPlaceholders = "";
            var equityHolderIds = new List<decimal>();
            if (dividend.IsPreviewDetail.HasValue)
            {
                equityHolderIds = (from e in context.EMS_DIVIDENDS
                                   join p in context.EMS_DIVIDEND_TRANSACTS
                                   on e.DIVIDENDID equals p.DIVIDENDID
                                   where p.DIVIDENDID == dividend.Id
                                   select p.EQUITYHOLDERID).ToList();

                if (equityHolderIds != null && equityHolderIds.Any())
                {
                    equityHolderIdPlaceholders = string.Join(", ", equityHolderIds.Select((_, index) => $":EQUITYHOLDERID{index}"));
                }
            }
            var cmdText = GetDividendSecurityInfoCommandText(dividend, equityHolderIdPlaceholders);
            var dividendTranslator = new DividendEnumTranslator();
            var planTranslator = new PlanEnumTranslator();
            var awardTranslator = new AwardEnumTranslator();
            var transactions = new List<DividendTransaction>();
            var multiCurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            using (var cmd = new OracleCommand(cmdText, conn))
            {
                cmd.BindByName = true;
                cmd.Parameters.Add(":SECURITYNAME", OracleDbType.Varchar2).Value = dividend.SecurityId;
                cmd.Parameters.Add(":SECURITYCURRENCY", OracleDbType.Varchar2).Value = dividend.SecurityCurrency;
                cmd.Parameters.Add(":PAYMENTDATE", OracleDbType.Date).Value = dividend.PaymentDate?.Date;
                cmd.Parameters.Add(":CALCPRICETYPE", OracleDbType.Decimal).Value = dividendTranslator.TranslateCalculationPrice(dividend.CalculationPrice).ToDecimal();
                if (dividend.CalculationMethod == CalculationMethod.CashPerShare &&
                dividend.PaymentMethod == DividendEquivalentType.Cash)
                {
                    cmd.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = DBNull.Value;
                }
                else
                {
                    if (dividend.CalculationPrice == CalculationPrice.UnderlyingSharesPurchasePrice)
                    {
                        cmd.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = DBNull.Value;
                    }
                    else
                    {
                        cmd.Parameters.Add(":CALCPRICE", OracleDbType.Decimal).Value = dividend.FmvForRecordDate;
                    }
                }
                cmd.Parameters.Add(":COMPANYID", OracleDbType.Decimal).Value = companyId;
                cmd.Parameters.Add(":DIVEQUIV", OracleDbType.Char, 1).Value =
                    awardTranslator.TranslateDividendEquivalentType(dividend.PaymentMethod);
                cmd.Parameters.Add(":CALCMETHOD", OracleDbType.Char, 1).Value = dividendTranslator.TranslateCalculationMethod(dividend.CalculationMethod);
                if (dividend.CalculationMethod == CalculationMethod.CashPerShare)
                {
                    cmd.Parameters.Add(":CASHPERSHARE", OracleDbType.Decimal).Value = dividend.PaymentAmountPerUnit;
                    cmd.Parameters.Add(":RATE", OracleDbType.Decimal).Value = DBNull.Value;
                }
                else
                {
                    cmd.Parameters.Add(":CASHPERSHARE", OracleDbType.Decimal).Value = DBNull.Value;
                    cmd.Parameters.Add(":RATE", OracleDbType.Decimal).Value = dividend.PaymentAmountPerUnit;
                }
                cmd.Parameters.Add(":ROUNDING", OracleDbType.Varchar2).Value =
                    planTranslator.TranslateRoundingRule(dividend.DividendRoundingRule, "EMS_ROUNDING");

                if (dividend.IsPreviewDetail.HasValue && equityHolderIds != null && equityHolderIds.Any())
                {
                    for (int i = 0; i < equityHolderIds.Count; i++)
                    {
                        cmd.Parameters.Add(new OracleParameter($":EQUITYHOLDERID{i}", equityHolderIds[i]));
                    }
                }

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var trans = PopulateDividendTransactionsFromReader(reader, multiCurrencyEnabled, false);
                            transactions.Add(trans);
                        }
                    }
                }
            }
            return transactions;
        }

        [Trace]
        private DividendTransaction PopulateDivEquivalentTransactionsFromReader(IDataReader reader, bool multiCurrencyEnabled)
        {
            var transaction = new DividendTransaction();
            transaction.Name = reader["NAME"]?.ToString();
            transaction.EquityHolderId = reader["EQUITYHOLDERID"]?.ToInt();
            transaction.RestrictedStockTypeCode = reader["RestrictedStockTypeCode"]?.ToString();
            transaction.SharesHeld = reader["SHARESHELD"]?.ToDecimal();
            transaction.SharesPaid = reader["SharesPaid"]?.ToDecimal();
            transaction.UnvestedUnits = reader["UnvestedUnits"]?.ToDecimal();
            transaction.AwardId = reader["RSAwardId"]?.ToInt();
            transaction.AwardNumber = reader["AWARDNUMBER"]?.ToString();
            transaction.StockOptionPlanId = reader["StockOptionPlanId"]?.ToDecimal();
            transaction.RSTypeCode = reader["RSTypeCode"]?.ToString();
            transaction.AwardDate = reader["AwardDate"] != DBNull.Value ? Convert.ToDateTime(reader["AwardDate"]) : (DateTime?)null;
            transaction.PaymentDate = reader["PaymentDate"]?.ToDateTime();
            transaction.CalcPrice = reader["CalcPrice"]?.ToDecimal();
            transaction.TotalPayment = reader["TotalPayment"]?.ToDecimal();
            transaction.CurrentResidualAmount = reader["currentResidualAmount"] != DBNull.Value ? reader["currentResidualAmount"]?.ToDecimal() : null;
            transaction.PreviousResidualAmount = reader["previousResidualAmount"] != DBNull.Value ? reader["previousResidualAmount"]?.ToDecimal() : null;
            transaction.ResidualShare = reader["RESIDUALSHARE"] != DBNull.Value ? reader["RESIDUALSHARE"]?.ToDecimal() : null;
            transaction.ResidualAdjustedDIVEQSIDSREF = reader["RESIDUALADJUSTEDDIVEQSIDSREF"] != DBNull.Value ? reader["RESIDUALADJUSTEDDIVEQSIDSREF"]?.ToString() : null;
            if (multiCurrencyEnabled)
            {
                transaction.SecurityCurrency = reader["SECURITYCURRENCY"]?.ToString();
            }
            return transaction;
        }

        [Trace]
        private DividendTransaction PopulateDividendTransactionsFromReader(IDataReader reader, bool multiCurrencyEnabled, bool isGrant = true)
        {
            var transaction = new DividendTransaction();
            transaction.Name = reader["NAME"]?.ToString();
            transaction.EquityHolderId = reader["EQUITYHOLDERID"]?.ToInt();
            transaction.RestrictedStockTypeCode = reader["RestrictedStockTypeCode"]?.ToString();
            transaction.SharesHeld = reader["SHARESHELD"]?.ToDecimal();
            transaction.SharesPaid = reader["SharesPaid"]?.ToDecimal();
            transaction.UnvestedUnits = reader["UnvestedUnits"]?.ToDecimal();
            transaction.AwardId = reader["RSAwardId"]?.ToInt();
            if (isGrant)
            {
                transaction.AwardNumber = reader["AWARDNUMBER"]?.ToString();
            }
            transaction.StockOptionPlanId = reader["StockOptionPlanId"]?.ToDecimal();
            transaction.RSTypeCode = reader["RSTypeCode"]?.ToString();
            transaction.AwardDate = reader["AwardDate"] != DBNull.Value ? Convert.ToDateTime(reader["AwardDate"]) : (DateTime?)null;
            transaction.PaymentDate = reader["PaymentDate"]?.ToDateTime();
            transaction.CalcPrice = reader["CalcPrice"]?.ToDecimal();
            transaction.TotalPayment = reader["TotalPayment"]?.ToDecimal();
            if (multiCurrencyEnabled)
            {
                transaction.SecurityCurrency = reader["SECURITYCURRENCY"]?.ToString();
            }

            return transaction;
        }

        [Trace]
        private string GetDividendSecurityInfoCommandText(Dividend dividend, string equityHolderIdPlaceholders)
        {
            var cmd = new StringBuilder();
            cmd.Append("select Name, RSAwardId, StockOptionPlanName, StockOptionPlanId, RSTypeCode, RestrictedStockTypeCode, AwardId, EquityHolderId, ");
            cmd.Append("AwardDate, PaymentDate, CalcPrice, to_char(CALCPRICE, '9,990.000000') as CalcPriceFormatted, SharesHeld, UnvestedUnits, VestedUnits, TotalPayment, SharesPaid," +
                       "null as Location,SECURITYCURRENCY from  ");
            cmd.Append("( select F_EMS_EQUITYHOLDER_NAME(u.equityholderid,'F') AS NAME,  ");
            cmd.Append("0 as rsawardid, ");
            cmd.Append("'' as STOCKOPTIONPLANNAME, ");
            cmd.Append("0 as STOCKOPTIONPLANID, ");
            cmd.Append(":SECURITYNAME as RSTYPECODE, ");
            cmd.Append(":SECURITYCURRENCY as SECURITYCURRENCY, ");
            cmd.Append("'' as RESTRICTEDSTOCKTYPECODE, ");
            cmd.Append("'' as AWARDID, ");
            cmd.Append("null as awarddate, u.EQUITYHOLDERID, ");
            cmd.Append(":PAYMENTDATE as PAYMENTDATE, ");
            cmd.Append("0 as UNVESTEDUNITS, 0 as vestedunits, ");
            cmd.Append("decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', 0) as CALCPRICE, ");
            cmd.Append("u.SHARESHELD, ");
            cmd.Append(":COMPANYID as companyid, ");
            cmd.Append("to_char(  ");
            cmd.Append("    PKG_EMS_DIVIDEND.F_GET_DIV_VALUE(u.SHARESHELD, :DIVEQUIV, :CALCMETHOD, :CASHPERSHARE, :RATE, decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', 0), :ROUNDING ), ");
            if (dividend.IsPreviewDetail.HasValue)
                cmd.Append("'9,999,999,990.000000') as TOTALPAYMENT, ");
            else
                cmd.Append("'9,999,999,990.00') as TOTALPAYMENT, ");
            cmd.Append("decode(:DIVEQUIV, 'C', '', 'S', PKG_EMS_DIVIDEND.F_GET_DIV_SHARES(u.SHARESHELD, ");
            cmd.Append("    :DIVEQUIV, :CALCMETHOD, :CASHPERSHARE, :RATE, decode(:CALCPRICETYPE, '2', :CALCPRICE, '1', 0), :ROUNDING)) as SHARESPAID ");
            cmd.Append("from EMS_TEMP_SECURITY_DIV u ");
            if (dividend.IsPreviewDetail.HasValue)
            {
                cmd.Append($" where EQUITYHOLDERID IN ({equityHolderIdPlaceholders})");
            }
            cmd.Append(" ) where SHARESHELD > 0 ");
            cmd.Append("order by NAME, awarddate, RSTYPECODE, STOCKOPTIONPLANNAME ");
            return cmd.ToString();
        }

        [Trace]
        private List<DividendAndDeu> QueryDividends(int companyId, Dictionary<string, List<string>> filters, string isInPreview)
        {
            var divPredicate = PredicateBuilder.True<EMS_DIVIDEND>();

            divPredicate = divPredicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId && x.ISINPREVIEW == isInPreview);
            var divFiltersPredicate = BuildDividendFilterPredicate(filters);

            divPredicate = divPredicate.And(divFiltersPredicate);
            if (restrictionPredicate != null)
            {
                divPredicate = divPredicate.And(x => x.EMS_DIVIDEND_TRANSACT.Any(
                    t => t.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(t.EMS_EQUITYHOLDER)));
            }

            var awardTranslator = new AwardEnumTranslator();
            var dividendTranslator = new DividendEnumTranslator();

            var dividends = new List<DividendAndDeu>();
            var entities =
                context.EMS_DIVIDENDS.AsExpandable().Where(divPredicate)
                .LeftJoin(context.BS__EMS_STOCK_OPTION_PLANS, div => div.STOCKOPTIONPLANID.Value, sop => sop.STOCKOPTIONPLANID, (div, sop) => new { div, sop })
                .LeftJoin(context.BS__LOOKUP_VALUES, divSop => divSop.div.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID.Value, lv => lv.LOOKUPID, (divSop, lv) => new { divSop, lv })
                .Where(x => x.lv.LOOKUPCATEGORYID == 11)
                .Select(x => new
                {
                    DividendId = x.divSop.div.DIVIDENDID,
                    Identifier = x.divSop.div.DIVIDENDIDENTIFIER,
                    DividendDate = x.divSop.div.DIVIDENDDATE,
                    FmvForRecordDate = x.divSop.div.MARKETPRICE,
                    PaymentDate = x.divSop.div.DIVIDENDISSUEDATE,
                    PaymentMethod = x.divSop.div.DIVIDENDTYPE,
                    StockOptionPlanId = x.divSop.div.STOCKOPTIONPLANID,
                    AwardType = x.divSop.div.RESTRICTEDSTOCKTYPECODE,
                    RecordDate = x.divSop.div.DIVIDENDDATE,
                    CashPaymentRate = x.divSop.div.CASHPERSHARE,
                    SharePaymentRate = x.divSop.div.DIVIDENDRATE,
                    AppliesTo = x.divSop.div.AWARDORSECURITY,
                    DividendOrDividendEquivalent = DividendOrDividendEquivalent.Dividend,
                    SecurityTypeId = x.divSop.div.BS__EMS_SECURITIES.SECURITYTYPELOOKUPID,
                    payout = (Decimal?)x.divSop.div.EMS_DIVIDEND_TRANSACT.Sum(y => y.TOTALDIVIDENDVALUE),
                    unvestedShares = (Decimal?)x.divSop.div.EMS_DIVIDEND_TRANSACT.Sum(y => y.SHARESHELD),
                    totalSharesPaid = (Decimal?)x.divSop.div.EMS_DIVIDEND_TRANSACT.Sum(y => y.TOTALSHARESISSUED),
                    securityCurrency = x.divSop.div.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                    planName = x.divSop.sop.STOCKOPTIONPLANNAME,
                    AwardOrSecurityType = x.lv.VALUE,
                });

            var divs = entities.ToList();
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            foreach (var entity in divs)
            {
                var dividend = new DividendAndDeu();
                dividend.Id = entity.DividendId.ToInt();
                dividend.DividendOrDividendEquivalent = entity.DividendOrDividendEquivalent;
                dividend.Identifier = entity.Identifier;
                dividend.StockOptionPlanId = entity.StockOptionPlanId.ToInt();
                dividend.PlanName = entity.planName;
                if (!string.IsNullOrEmpty(entity.AwardType))
                {
                    dividend.RestrictedStockTypeCode = awardTranslator.TranslateAwardType(entity.AwardType);
                }
                dividend.AppliesTo = dividendTranslator.TranslateDividendAppliesTo(entity.AppliesTo);
                if (dividend.AppliesTo == DividendAppliesTo.Security)
                {
                    dividend.AwardOrSecurityType = entity.AwardOrSecurityType;
                }
                else if (dividend.AppliesTo == DividendAppliesTo.Grant && !string.IsNullOrEmpty(entity.AwardType))
                {
                    dividend.AwardOrSecurityType = awardTranslator.TranslateAwardType(entity.AwardType).ToString();
                }
                dividend.RecordDate = entity.RecordDate.Date;
                dividend.PaymentMethod = string.IsNullOrEmpty(entity.PaymentMethod) ? DividendEquivalentType.NA : awardTranslator.TranslateDividendEquivalentType(entity.PaymentMethod);
                dividend.FmvForRecordDate = entity.FmvForRecordDate;
                dividend.PaymentDate = entity.PaymentDate?.Date;
                dividend.Identifier = entity.Identifier;
                dividend.DividendRate = entity.SharePaymentRate;

                if (dividend.DividendRate == null)
                {
                    dividend.PaymentAmountPerUnit = entity.CashPaymentRate;
                }

                dividend.SharesPaid = entity.totalSharesPaid;
                dividend.UnvestedShares = entity.unvestedShares;
                dividend.TotalPayment = entity.payout;
                dividend.IsProcessed = false;
                if (multicurrencyEnabled)
                {
                    dividend.SecurityCurrency = entity.securityCurrency;
                }
                dividends.Add(dividend);
            }
            return dividends;
        }

        [Trace]
        private Expression<Func<EMS_DIVIDEND, bool>> BuildDividendFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var awardTranslator = new AwardEnumTranslator();
            var predicate = PredicateBuilder.True<EMS_DIVIDEND>();

            if (filters.ContainsKey("identifier") && filters["identifier"].Count > 0)
            {
                var searchItem = filters["identifier"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.DIVIDENDIDENTIFIER.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x =>
                    x.STOCKOPTIONPLANID.HasValue &&
                    x.BS__EMS_SECURITIES.BS__EMS_STOCK_OPTION_PLAN
                            .Any(a => a.STOCKOPTIONPLANNAME.Contains(searchItem)));
            }

            if (filters.ContainsKey("recordDate") && filters["recordDate"].Count > 0)
            {
                var startDate = filters["recordDate"][0].ToDateTime().Date;
                var endDate = filters["recordDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.DIVIDENDDATE >= startDate && x.DIVIDENDDATE <= endDate);
            }

            if (filters.ContainsKey("paymentDate") && filters["paymentDate"].Count > 0)
            {
                var startDate = filters["paymentDate"][0].ToDateTime().Date;
                var endDate = filters["paymentDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.DIVIDENDISSUEDATE >= startDate && x.DIVIDENDISSUEDATE <= endDate);
            }

            if (filters.ContainsKey("awardOrSecurityType") && filters["awardOrSecurityType"].Count > 0)
            {
                var searchItems = filters["awardOrSecurityType"].ToList();
                var types = new List<string>();

                var predicateOr = PredicateBuilder.False<EMS_DIVIDEND>();
                foreach (var item in searchItems)
                {
                    var type = awardTranslator.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    if (!types.Contains(type))
                    {
                        predicateOr = predicateOr.Or(x => x.RESTRICTEDSTOCKTYPECODE == type);
                        types.Add(type);
                    }
                }
                predicate = predicate.And(predicateOr);
            }

            if (filters.ContainsKey("paymentMethod") && filters["paymentMethod"].Count > 0)
            {
                var searchItems = filters["paymentMethod"].ToList();
                var methods = new List<string>();

                var predicateOr = PredicateBuilder.False<EMS_DIVIDEND>();
                foreach (var item in searchItems)
                {
                    var itemMethod = awardTranslator.TranslateDividendEquivalentType(item.GetValueFromDescription<DividendEquivalentType>());
                    if (!methods.Contains(itemMethod))
                    {
                        predicateOr = predicateOr.Or(x => x.DIVIDENDTYPE == itemMethod);
                        methods.Add(itemMethod);
                    }
                }

                predicate = predicate.And(predicateOr);
            }

            if (filters.ContainsKey("dividendRate") && filters["dividendRate"].Count > 0)
            {
                var searchItem = filters["dividendRate"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.DIVIDENDRATE.HasValue && x.DIVIDENDRATE == searchItem);
            }

            if (filters.ContainsKey("paymentAmountPerUnit") && filters["paymentAmountPerUnit"].Count > 0)
            {
                var searchItem = filters["paymentAmountPerUnit"].FirstOrDefault();
                // Filter by amount
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.CASHPERSHARE.HasValue && x.CASHPERSHARE == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("unvestedShares") && filters["unvestedShares"].Count > 0)
            {
                var searchItem = filters["unvestedShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_DIVIDEND_TRANSACT.Sum(a => a.SHARESHELD) == searchItem);
            }

            if (filters.ContainsKey("totalPayment") && filters["totalPayment"].Count > 0)
            {
                var searchItem = filters["totalPayment"].FirstOrDefault();
                // Filter by amount
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x =>
                    (OracleFunctions.F_EMS_ROUND(x.EMS_DIVIDEND_TRANSACT.Sum(a => a.TOTALDIVIDENDVALUE), "", 2)) == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("fmvForRecordDate") && filters["fmvForRecordDate"].Count > 0)
            {
                var searchItem = filters["fmvForRecordDate"].FirstOrDefault();

                // Filter by fmv
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.MARKETPRICE == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("sharesPaid") && filters["sharesPaid"].Count > 0)
            {
                var searchItem = filters["sharesPaid"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_DIVIDEND_TRANSACT.Sum(a => a.TOTALSHARESISSUED) == searchItem);
            }

            return predicate;
        }

        [Trace]
        private List<DividendAndDeu> QueryDividendEquivalents(int companyId, Dictionary<string, List<string>> filters, string isInPreview)
        {
            var divEquivPredicate = PredicateBuilder.True<EMS_DIV_EQUIV_PAYMENT>();
            divEquivPredicate =
               divEquivPredicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId && x.ISINPREVIEW == isInPreview);

            if (restrictionPredicate != null)
            {
                divEquivPredicate = divEquivPredicate.And(x => x.EMS_DIV_EQUIVALENTS.Any(
                    d => d.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(d.EMS_RS_AWARD.EMS_EQUITYHOLDER)));
            }

            var divFiltersPredicate = BuildDEFilterPredicate(filters);
            divEquivPredicate = divEquivPredicate.And(divFiltersPredicate);

            var awardTranslator = new AwardEnumTranslator();
            var dividends = new List<DividendAndDeu>();
            var entities =
                context.EMS_DIV_EQUIV_PAYMENTS.AsExpandable().Where(divEquivPredicate)
                    .Select(x => new
                    {
                        DividendId = x.DIVEQUIVPAYMENTID,
                        StockOptionPlanId = (decimal?)x.STOCKOPTIONPLANID,
                        PlanName = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME,
                        RestrictedStockTypeCode = x.RESTRICTEDSTOCKTYPECODE,
                        RecordDate = x.DIVDATE,
                        DividendType = x.DIVEQUIV,
                        fmv = x.FMV,
                        PaymentDate = x.PAYMENTDATE,
                        DividendEquivalentIdentifier = x.DIVEQUIVALENTIDENTIFIER,
                        CashPaymentRate = x.CASHPAYMENTRATE,
                        SharePaymentRate = x.SHAREPAYMENTRATE,
                        DividendOrDividendEquivalent = DividendOrDividendEquivalent.DividendEquivalent,
                        TotalPayment = x.EMS_DIV_EQUIVALENTS.Sum(y => y.DIVIDEND),
                        TotalUnvested = x.EMS_DIV_EQUIVALENTS.Sum(y => y.UNVESTEDUNITS),
                        TotalSharesPaid = x.EMS_DIV_EQUIVALENTS.Sum(y => y.NRSHARES),
                        SecurityCurrency = x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY,
                        IsProcessed = OracleFunctions.F_WRAP_IS_DEU_PAYMENT_PROCESSED(x.DIVEQUIVPAYMENTID),
                    });

            var divEquivs = entities.ToList();

            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);

            foreach (var entity in divEquivs)
            {
                var dividend = new DividendAndDeu();
                dividend.Id = entity.DividendId.ToInt();
                dividend.DividendOrDividendEquivalent = entity.DividendOrDividendEquivalent;
                dividend.StockOptionPlanId = entity.StockOptionPlanId.ToInt();
                dividend.PlanName = entity.PlanName;
                if (!string.IsNullOrEmpty(entity.RestrictedStockTypeCode))
                {
                    dividend.RestrictedStockTypeCode = awardTranslator.TranslateAwardType(entity.RestrictedStockTypeCode);
                }
                dividend.AwardOrSecurityType = awardTranslator.TranslateAwardType(entity.RestrictedStockTypeCode).ToString();
                dividend.RecordDate = entity.RecordDate.Date;
                dividend.PaymentMethod = awardTranslator.TranslateDividendEquivalentType(entity.DividendType);
                dividend.FmvForRecordDate = entity.fmv;
                dividend.PaymentDate = entity.PaymentDate?.Date;
                dividend.Identifier = entity.DividendEquivalentIdentifier;
                dividend.PaymentAmountPerUnit = dividend.PaymentMethod == DividendEquivalentType.Cash || dividend.PaymentMethod == DividendEquivalentType.CashAccrued ? entity.CashPaymentRate : entity.SharePaymentRate;
                dividend.TotalPayment = entity.TotalPayment;
                dividend.UnvestedShares = entity.TotalUnvested;
                dividend.SharesPaid = entity.TotalSharesPaid;
                var paymentId = new OracleParameter("InDeuPaymentId", OracleDbType.Int64).Value = dividend.Id;
                var parameter = new[] { paymentId };
                if (isInPreview == Y)
                    dividend.IsProcessed = false;
                else
                    dividend.IsProcessed = entity.IsProcessed == Y;
                if (multicurrencyEnabled)
                {
                    dividend.SecurityCurrency = entity.SecurityCurrency;
                }
                dividends.Add(dividend);
            }
            return dividends;
        }

        [Trace]
        private Expression<Func<EMS_DIV_EQUIV_PAYMENT, bool>> BuildDEFilterPredicate(Dictionary<string, List<string>> filters)
        {
            var awardTranslator = new AwardEnumTranslator();
            var predicate = PredicateBuilder.True<EMS_DIV_EQUIV_PAYMENT>();

            if (filters.ContainsKey("identifier") && filters["identifier"].Count > 0)
            {
                var searchItem = filters["identifier"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.DIVEQUIVALENTIDENTIFIER.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = filters["planName"].FirstOrDefault()?.ToLower();
                predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME.ToLower().Contains(searchItem));
            }

            if (filters.ContainsKey("recordDate") && filters["recordDate"].Count > 0)
            {
                var startDate = filters["recordDate"][0].ToDateTime().Date;
                var endDate = filters["recordDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.DIVDATE >= startDate && x.DIVDATE <= endDate);
            }

            if (filters.ContainsKey("paymentDate") && filters["paymentDate"].Count > 0)
            {
                var startDate = filters["paymentDate"][0].ToDateTime().Date;
                var endDate = filters["paymentDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.PAYMENTDATE.HasValue
                                               && x.PAYMENTDATE >= startDate && x.PAYMENTDATE <= endDate);
            }

            if (filters.ContainsKey("awardOrSecurityType") && filters["awardOrSecurityType"].Count > 0)
            {
                var searchItems = filters["awardOrSecurityType"].ToList();
                var types = new List<string>();

                var predicateOr = PredicateBuilder.False<EMS_DIV_EQUIV_PAYMENT>();
                foreach (var item in searchItems)
                {
                    var type = awardTranslator.TranslateAwardType(item.GetValueFromDescription<AwardType>(), "");
                    if (!types.Contains(type))
                    {
                        predicateOr = predicateOr.Or(x => x.RESTRICTEDSTOCKTYPECODE == type);
                        types.Add(type);
                    }
                }
                predicate = predicate.And(predicateOr);
            }

            if (filters.ContainsKey("paymentMethod") && filters["paymentMethod"].Count > 0)
            {
                var searchItems = filters["paymentMethod"].ToList();
                var methods = new List<string>();

                var predicateOr = PredicateBuilder.False<EMS_DIV_EQUIV_PAYMENT>();
                foreach (var item in searchItems)
                {
                    var itemMethod = awardTranslator.TranslateDividendEquivalentType(item.GetValueFromDescription<DividendEquivalentType>());
                    if (!methods.Contains(itemMethod))
                    {
                        predicateOr = predicateOr.Or(x => x.DIVEQUIV == itemMethod);
                        methods.Add(itemMethod);
                    }
                }

                predicate = predicate.And(predicateOr);
            }

            //dividendRate - does not exist for deu payment

            if (filters.ContainsKey("paymentAmountPerUnit") && filters["paymentAmountPerUnit"].Count > 0)
            {
                var searchItem = filters["paymentAmountPerUnit"].FirstOrDefault();
                // Filter by amount
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.SHAREPAYMENTRATE.HasValue && x.SHAREPAYMENTRATE == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("unvestedShares") && filters["unvestedShares"].Count > 0)
            {
                var searchItem = filters["unvestedShares"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_DIV_EQUIVALENTS.Sum(a => a.UNVESTEDUNITS) == searchItem);
            }

            if (filters.ContainsKey("totalPayment") && filters["totalPayment"].Count > 0)
            {
                var searchItem = filters["totalPayment"].FirstOrDefault();

                // Filter by amount
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x =>
                    (OracleFunctions.F_EMS_ROUND(x.EMS_DIV_EQUIVALENTS.Sum(a => a.DIVIDEND), "", 2)) == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("fmvForRecordDate") && filters["fmvForRecordDate"].Count > 0)
            {
                var searchItem = filters["fmvForRecordDate"].FirstOrDefault();

                // Filter by fmv
                string number = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(number))
                {
                    var searchNumber = number.ToDecimal();
                    predicate = predicate.And(x => x.FMV == searchNumber);
                }

                // Filter by currency code
                string letters = searchItem.TakeLetters().Truncate(3).ToUpperInvariant();
                if (!string.IsNullOrEmpty(letters))
                {
                    predicate = predicate.And(x => x.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY.StartsWith(letters));
                }
            }

            if (filters.ContainsKey("sharesPaid") && filters["sharesPaid"].Count > 0)
            {
                var searchItem = filters["sharesPaid"].FirstOrDefault().ToDecimal();
                predicate = predicate.And(x => x.EMS_DIV_EQUIVALENTS.Sum(a => a.NRSHARES) == searchItem);
            }

            return predicate;
        }

        [Trace]
        private List<DividendTransaction> GetDividendTransactions(int companyId, int pageSize, int page)
        {
            var predicate = PredicateBuilder.True<EMS_DIVIDEND_TRANSACT>();

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_EQUITYHOLDER) && x.ISINPREVIEW == "N");
            }

            var transactions = new List<DividendTransaction>();
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            var entities = context.EMS_DIVIDEND_TRANSACTS.AsExpandable().Where(predicate).Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
            {
                equityHolderId = x.EMS_EQUITYHOLDER.EQUITYHOLDERID,
                equityHolderCode = x.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                RESTRICTEDSTOCKTYPECODE = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.RESTRICTEDSTOCKTYPECODE),
                GrantDate = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.AWARDDATE),
                AwardNumber = context.EMS_RS_AWARDS.Where(y => y.RSAWARDID == x.AWARDID).Max(y => y.AWARDNUMBER),
                seqNumber = x.DIVSEQUENCENUMBER,
                sharesHeld = x.SHARESHELD,
                payout = x.TOTALDIVIDENDVALUE,
                dividendEquivalentId = x.DIVIDENDXACTID,
                taxableComp = x.TAXABLECOMP,
                sharesIssued = x.TOTALSHARESISSUED,
                securityCurrency = multicurrencyEnabled ? x.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null
            }).OrderBy(x => x.equityHolderId).Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in entities)
            {
                var transaction = new DividendTransaction();
                transaction.EquityHolderId = entity.equityHolderId.ToInt();
                var equityHolderIdParam = new OracleParameter("equityholderid", OracleDbType.Int64).Value = entity.equityHolderId;
                var parameters = new[] { equityHolderIdParam };
                transaction.Name = context.Database.SqlQuery<string>("SELECT F_EMS_EQUITYHOLDER_NAME(:equityholderid,'F') FROM dual", parameters).FirstOrDefault();
                transaction.RestrictedStockTypeCode = entity.RESTRICTEDSTOCKTYPECODE == "U"
                    ? "RSU"
                    : entity.RESTRICTEDSTOCKTYPECODE;
                transaction.EquityHolderCode = entity.equityHolderCode;
                transaction.SharesHeld = entity.sharesHeld;
                transaction.TotalPayment = entity.payout;
                transaction.SharesPaid = entity.sharesIssued;
                transaction.AwardDate = entity.GrantDate;
                transaction.SequenceNumber = entity.seqNumber;
                transaction.AwardNumber = entity.AwardNumber;
                transaction.SecurityCurrency = entity.securityCurrency;
                transactions.Add(transaction);
            }
            return transactions;
        }

        [Trace]
        private List<DividendTransaction> GetDividendEquivalentTransactions(int companyId, int pageSize, int page)
        {
            var transactions = new List<DividendTransaction>();
            var dateInFarFuture = DateTime.Now.AddYears(4000);
            var multicurrencyEnabled = _featureRepository.IsMulticurrencyEnabled(companyId);
            bool enableDividendProcessingNextgen = _featureRepository.IsFeatureEnabled(FeatureCode.EnableDividendProcessingNextgen, companyId).Enabled;

            var predicate = PredicateBuilder.True<EMS_DIV_EQUIVALENTS>();

            if (restrictionPredicate != null)
            {
                predicate = predicate.And(x => x.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(x.EMS_RS_AWARD.EMS_EQUITYHOLDER) && x.ISINPREVIEW == "N");
            }

            var entities = context.EMS_DIV_EQUIVALENTS.AsExpandable().Where(predicate).Where(x => x.EMS_DIV_EQUIV_PAYMENT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.COMPANYID == companyId).Select(x => new
            {
                equityHolderId = x.EMS_RS_AWARD.EQUITYHOLDERID,
                equityHolderCode = x.EMS_RS_AWARD.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                awardDate = x.EMS_RS_AWARD.AWARDDATE,
                awardNumber = x.EMS_RS_AWARD.AWARDNUMBER,
                seqNumber = x.DESEQUENCENUMBER,
                rsTypeCode = x.EMS_RS_AWARD.RESTRICTEDSTOCKTYPECODE,
                sharesHeld = x.UNVESTEDUNITS,
                payout = x.DIVIDEND,
                cancelled = x.DECANCELLED,
                taxableCompt = x.DIVIDEND,
                divididendEquivId = x.DIVEQUIVALENTSID,
                divEquiv = x.EMS_DIV_EQUIV_PAYMENT.DIVEQUIV,
                nrshares = x.NRSHARES,
                securityCurrency = multicurrencyEnabled ? x.EMS_DIV_EQUIV_PAYMENT.BS__EMS_STOCK_OPTION_PLAN.BS__EMS_SECURITIES.STOCKEXCHANGECURRENCY : null,
                vestedUnits = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(y => y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && y.VESTDATE <= DateTime.Now
                                && y.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(z => z.VESTINGSCHEDULEID == y.VESTINGSCHEDULEID && z.ASOFDATE <= DateTime.Now)
                                .Max(z => z.ASOFDATE)).Sum(y => y.SHARESVESTED),
                unvestedUnits = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(y => y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && y.VESTDATE > DateTime.Now
                                && y.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(z => z.VESTINGSCHEDULEID == y.VESTINGSCHEDULEID && z.ASOFDATE <= DateTime.Now)
                                .Max(z => z.ASOFDATE)).Sum(y => y.SHARESVESTED),

                cancelledUnitsWithCanpReason = context.EMS_DEU_CANCELLATIONS.Join(context.EMS_RS_AWARD_CANCELLATIONS, deu1 => deu1.RSCANCELLATIONID, rs => rs.RSCANCELLATIONID, (deu1, rs) => new { deu1, rs })
                    .Where(t => t.deu1.DIVEQUIVALENTSID == x.DIVEQUIVALENTSID &&
                                 t.deu1.CANCELLATIONDATE <= DateTime.Now && t.deu1.CANCELLATIONREASON == "CANP" &&
                                 t.deu1.VESTASOFDATE == context.EMS_DEU_CANCELLATIONS
                                     .Where(z => z.DIVEQUIVALENTSID == t.deu1.DIVEQUIVALENTSID &&
                                                 z.VESTASOFDATE <= DateTime.Now)
                                     .Max(z => z.VESTASOFDATE))
                    .Select(t => (decimal?)t.deu1.SHARESCANCELLED).Sum(),
                cancelledUnitsWithCantReason = context.EMS_DEU_CANCELLATIONS.Join(context.EMS_RS_AWARD_CANCELLATIONS, deu1 => deu1.RSCANCELLATIONID, rs => rs.RSCANCELLATIONID, (deu1, rs) => new { deu1, rs })
                    .Where(t => t.deu1.DIVEQUIVALENTSID == x.DIVEQUIVALENTSID &&
                                 t.deu1.CANCELLATIONDATE <= DateTime.Now && t.deu1.CANCELLATIONREASON == "T" &&
                                 t.deu1.VESTASOFDATE == context.EMS_DEU_CANCELLATIONS
                                     .Where(z => z.DIVEQUIVALENTSID == t.deu1.DIVEQUIVALENTSID &&
                                                 z.VESTASOFDATE <= DateTime.Now)
                                     .Max(z => z.VESTASOFDATE))
                    .Select(t => (decimal?)t.deu1.SHARESCANCELLED).Sum(),
                cancelledUnits = context.EMS_DEU_CANCELLATIONS.Join(context.EMS_RS_AWARD_CANCELLATIONS, deu1 => deu1.RSCANCELLATIONID, rs => rs.RSCANCELLATIONID, (deu1, rs) => new { deu1, rs })
                    .Where(t => t.deu1.DIVEQUIVALENTSID == x.DIVEQUIVALENTSID &&
                                 t.deu1.CANCELLATIONDATE <= DateTime.Now &&
                                 t.deu1.VESTASOFDATE == context.EMS_DEU_CANCELLATIONS
                                     .Where(z => z.DIVEQUIVALENTSID == t.deu1.DIVEQUIVALENTSID &&
                                                 z.VESTASOFDATE <= DateTime.Now)
                                     .Max(z => z.VESTASOFDATE))
                    .Select(t => (decimal?)t.deu1.SHARESCANCELLED).Sum(),

                sharesIncrementalUnit = context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(y => y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID && DateTime.Now <= y.VESTDATE
                                           && y.VESTDATE <= dateInFarFuture
                                           && y.ASOFDATE == context.BS__EMS_VESTING_SCHED_SEGMENTS.Where(z => z.VESTINGSCHEDULEID == y.VESTINGSCHEDULEID
                                                               && z.ASOFDATE >= DateTime.Now && z.ASOFDATE <= dateInFarFuture).Max(z => z.ASOFDATE)).Sum(y => (decimal?)y.INCREMENTALSHARES),

                ResidualAmount = enableDividendProcessingNextgen ? x.RESIDUALAMOUNT : null

            })
                .OrderBy(x => x.equityHolderId)
                .Skip(pageSize * (page - 1))
                .Take(pageSize)
                .Select(entity => new DividendTransaction()
                {
                    EquityHolderId = entity.equityHolderId.Value,
                    EquityHolderCode = entity.equityHolderCode,
                    AwardDate = entity.awardDate,
                    AwardNumber = entity.awardNumber,
                    SequenceNumber = entity.seqNumber,
                    Name = OracleFunctions.F_EMS_EQUITYHOLDER_NAME(entity.equityHolderId.Value, "F", null, null),
                    RestrictedStockTypeCode = entity.rsTypeCode == "U"
                        ? "RSU"
                        : entity.rsTypeCode,
                    SharesHeld = entity.sharesHeld,
                    TotalPayment = entity.payout,
                    SharesPaid = entity.divEquiv == "C" || entity.divEquiv == "A" ? null : entity.nrshares,
                    VestedUnits = (entity.vestedUnits ?? 0) - (entity.cancelledUnitsWithCanpReason ?? 0) + (entity.sharesIncrementalUnit ?? 0),
                    UnvestedUnits = (entity.unvestedUnits ?? 0) - (entity.cancelledUnitsWithCantReason ?? 0),
                    CancelledShares = entity.cancelledUnits ?? 0,
                    SecurityCurrency = entity.securityCurrency,
                    CurrentResidualAmount = entity.ResidualAmount
                });
            transactions = entities.ToList();
            return transactions;
        }

        [Trace]
        public void SetRestrictionPredicate(int userId, int companyId)
        {
            if (restrictionPredicate == null)
            {
                restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            }
        }

        [Trace]
        private RoundingRule GetVestingRoundingRule(int stockOptionPlanId)
        {
            var ruleCode = context.BS__EMS_STOCK_OPTION_PLANS
                .Where(x => x.STOCKOPTIONPLANID == stockOptionPlanId)
                .Select(x => x.VESTROUNDING)
                .FirstOrDefault();

            var rule = string.IsNullOrEmpty(ruleCode)
                ? RoundingRule.Down
                : new PlanEnumTranslator().TranslateRoundingRule(ruleCode);

            return rule;
        }

        [Trace]
        private async Task<bool> ValidateDividents(int id)
        {
            var predicateDiv = PredicateBuilder.True<EMS_DIVIDEND>();
            predicateDiv = predicateDiv.And(x => x.DIVIDENDID == id);
            if (restrictionPredicate != null)
            {
                predicateDiv = predicateDiv.And(x => x.EMS_DIVIDEND_TRANSACT.Any(
                    t => t.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(t.EMS_EQUITYHOLDER)));
            }
            return await context.EMS_DIVIDENDS.AsExpandable().AnyAsync(predicateDiv);
        }

        [Trace]
        private async Task<bool> ValidateDividentEquivalents(int id)
        {
            var predicateDeu = PredicateBuilder.True<EMS_DIV_EQUIV_PAYMENT>();
            predicateDeu = predicateDeu.And(x => x.DIVEQUIVPAYMENTID == id);

            if (restrictionPredicate != null)
            {
                predicateDeu = predicateDeu.And(x => x.EMS_DIV_EQUIVALENTS.Any(
                   d => d.EMS_RS_AWARD.EMS_EQUITYHOLDER != null && restrictionPredicate.Invoke(d.EMS_RS_AWARD.EMS_EQUITYHOLDER)));
            }
            return await context.EMS_DIV_EQUIV_PAYMENTS.AsExpandable().AnyAsync(predicateDeu);
        }

        [Trace]
        public async Task<bool> ValidateFilter(Dictionary<string, int> ids, int userId, int companyId, EquityHolderFilterLevel level)
        {
            var id = 0;
            if (ids.ContainsKey("id"))
            {
                id = ids["id"];
            }
            restrictionPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);

            switch (level)
            {
                case EquityHolderFilterLevel.Div:
                    return await ValidateDividents(id);

                case EquityHolderFilterLevel.Deu:
                    return await ValidateDividentEquivalents(id);
            }

            return true;
        }
        public List<ChildGrantResponseDTO> GetCreatedChildGrantNumbers(ChildGrantNumberDTO data)
        {
            var createdChildOptions = context.BS__EMS_OPTION_GRANTS
                .Where(record => data.OptionIds.Contains(record.GRANTID))
                .Join(context.EMS_GRANT_TRANSFERS,
                    op => op.GRANTID,
                    tr => tr.OPTIONID,
                    (op, tr) => new
                    {
                        TransactionId = tr.TRANSACTIONID,
                        Grantnumber = op.GRANTNUMBER
                    })
                .GroupBy(grp => grp.TransactionId)
                .Select(each => new ChildGrantResponseDTO
                {
                    TransactionId = each.Key,
                    Grantnumber = each.Select(grant => grant.Grantnumber).OrderBy(eachGrant => eachGrant).ToList()
                }).ToList();
            var createdChildAwards = context.EMS_RS_AWARDS
                .Where(record => data.AwardIds.Contains(record.RSAWARDID))
                .Join(context.EMS_GRANT_TRANSFERS,
                    rs => rs.RSAWARDID,
                    tr => tr.AWARDID,
                    (rs, tr) => new
                    {
                        TransactionId = tr.TRANSACTIONID,
                        Grantnumber = rs.AWARDNUMBER
                    })
                .GroupBy(grp => grp.TransactionId)
                .Select(each => new ChildGrantResponseDTO
                {
                    TransactionId = each.Key,
                    Grantnumber = each.Select(grant => grant.Grantnumber).OrderBy(eachGrant => eachGrant).ToList()
                }).ToList();

            var resultData = new List<ChildGrantResponseDTO>();
            resultData.AddRange(createdChildAwards);
            resultData.AddRange(createdChildOptions);
            return resultData;
        }

        [Trace]
        private async Task<List<DividendTransaction>> FilterPreviews(List<DividendTransaction> transactions, int userId, int companyId)
        {
            var filterPredicate = _fieldLevelRestrictionFilterRepository.GetFilterPredicate<EMS_EQUITYHOLDER>(userId, companyId);
            var equityHolderIds = transactions.Where(dt => dt.EquityHolderId != null).Select(dt => dt.EquityHolderId).Distinct().ToList();

            var combinedPredicate = PredicateBuilder.True<EMS_EQUITYHOLDER>();
            combinedPredicate = combinedPredicate.And(x => equityHolderIds.Contains(x.EQUITYHOLDERID));
            combinedPredicate = combinedPredicate.And(x => x.COMPANYID == companyId).And(filterPredicate);

            var matchingEquityHolders = await context.EMS_EQUITYHOLDERS.AsExpandable()
                .Where(combinedPredicate)
                .Select(x => x.EQUITYHOLDERID)
                .Distinct()
                .ToListAsync();

            var filteredTransactions = transactions.Where(dt => matchingEquityHolders.Contains(dt.EquityHolderId.GetValueOrDefault())).ToList();

            return filteredTransactions;
        }

        [Trace]
        public void CancelTransferDEUs(int companyId, TransferData transferData)
        {
            var parentId = transferData.ParentAwardId != null ? transferData.ParentAwardId : transferData.ParentOptionId;
            var deus = GetDeuDetailsForCancellations(parentId.ToInt(), transferData.Cancellation.VestingAsOfdate, companyId);

            foreach (var deuCancellationSegment in transferData.DeuCancellationSegments)
            {
                var deuCancelShares = deuCancellationSegment.CancelShares;
                foreach (var deu in deus)
                {
                    // Cancelling shares in a segment from each DEU in FIFO order
                    var vestingSegment = deu.VestingSegments.Find(v => v.SegmentNumber == deuCancellationSegment.SegmentNumber);

                    // If number of shares to be cancelled is more than the shares available in the DEU segment
                    if (deuCancelShares > vestingSegment.Shares - vestingSegment.CancelledShares)
                    {
                        vestingSegment.CancelShares = vestingSegment.Shares - vestingSegment.CancelledShares;
                        deuCancelShares -= vestingSegment.CancelShares;
                    }

                    else
                    {
                        vestingSegment.CancelShares = deuCancelShares;
                        break;
                    }
                }
            }

            // Data ready to be cancelled after preprocessing
            transferData.Cancellation.DeuCancellations = deus;
        }
    }
}
