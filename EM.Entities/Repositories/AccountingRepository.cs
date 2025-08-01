using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting;
using EM.BusinessLogic.Accounting.Enums;
using EM.BusinessLogic.Accounting.LockDowns;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Accounting.PeriodsEndClose;
using EM.BusinessLogic.Accounting.RechargeDetails;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.BackgroundJobs;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.DomainServices.XIgnite.Models;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Users;
using EM.DTO.Companies;
using EM.DTO.Taxes;
using EM.Entities.Accounting;
using EM.Entities.Companies;
using EM.Entities.Enums;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.EquityHolderAttributeMapping;
using EM.Entities.Helpers;
using EM.Entities.Plans;
using EM.Entities.Results;
using EM.Entities.Securities;
using EM.Utilities.Extensions;
using Hangfire;
using LinqKit;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace EM.Entities.Repositories
{
    public class AccountingRepository : SessionInfoRepository, IAccountingRepository
    {
        private readonly ReverseLookup _reverseLookup;
        private readonly IXignite _xignite;
        private static readonly Serilog.ILogger Log = Serilog.Log.ForContext<AccountingRepository>();
        private readonly IFeatureRepository _featureRepository;

        public AccountingRepository(IOracleContext databaseContext, IXignite xIgnite, IFeatureRepository featureRepository)
            : base(databaseContext)
        {
            _reverseLookup = new ReverseLookup(databaseContext);
            _xignite = xIgnite;
            _featureRepository = featureRepository;
        }

        [Trace]
        public List<ForfeiturePercentage> GetForfeiturePercetagesList(int companyId)
        {
            return QueryForfeiturePercentages(companyId, null);
        }

        [Trace]
        public ForfeiturePercentage GetForfeiturePercentage(int companyId, int forfeiturePercentageId)
        {
            return QueryForfeiturePercentages(companyId, forfeiturePercentageId).FirstOrDefault();
        }

        [Trace]
        public List<PricingTermExpectedLife> GetExpectedLivesList(int companyId)
        {
            return QueryExpectedLives(companyId, null);
        }

        [Trace]
        public PricingTermExpectedLife GetExpectedLife(int companyId, int expectedLifeId)
        {
            return QueryExpectedLives(companyId, expectedLifeId).FirstOrDefault();
        }

        [Trace]
        public List<DividendRate> GetDividendRates(int companyId)
        {
            return QueryDividendRates(companyId);
        }

        [Trace]
        public List<VolatilityRate> GetVolatilityRatesList(int companyId)
        {
            return QueryVolatilityRates(companyId, null);
        }

        [Trace]
        public VolatilityRate GetVolatilityRate(int companyId, DateTime asOfDate)
        {
            return QueryVolatilityRates(companyId, asOfDate).FirstOrDefault();
        }

        [Trace]
        public List<PeerGroupVolatility> GetPeerGroupVolatilitiesList(int companyId)
        {
            return QueryPeerGroupVolatilities(companyId, null);
        }

        [Trace]
        public PeerGroupVolatility GetPeerGroupVolatility(int companyId, int peerGroupVolatilityId)
        {
            return QueryPeerGroupVolatilities(companyId, peerGroupVolatilityId).FirstOrDefault();
        }

        [Trace]
        public List<AnalyticsPerformanceFactor> GetAnalyticsPerformanceFactorsList(int companyId)
        {
            return QueryAnalyticsPerformanceFactors(companyId, null);
        }

        [Trace]
        public AnalyticsPerformanceFactor GetAnalyticsPerformanceFactor(int companyId, int APFId)
        {
            return QueryAnalyticsPerformanceFactors(companyId, APFId).FirstOrDefault();
        }

        [Trace]
        public List<EVFPerformanceFactor> GetEvfPerformanceFactorsList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false)
        {
            return QueryEVFPerformanceFactors(companyId, null, pageSize, page, filters, sortColumn, sortDescending);
        }

        [Trace]
        public EVFPerformanceFactor GetEvfPerformanceFactor(int companyId, int EVFId)
        {
            return QueryEVFPerformanceFactors(companyId, EVFId, 1, 1).FirstOrDefault();
        }

        [Trace]
        public List<ExpectedPerformanceFactor> GetExpectedPerformanceFactorsList(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false)
        {
            return QueryExpectedPerformanceFactors(companyId, null, pageSize, page, filters, sortColumn, sortDescending);
        }

        [Trace]
        public ExpectedPerformanceFactor GetExpectedPerformanceFactor(int companyId, int performanceFactorId)
        {
            return QueryExpectedPerformanceFactors(companyId, performanceFactorId, 1, 1).FirstOrDefault();
        }

        [Trace]
        public List<PerformanceFlag> GetExpectedPerformanceFlagsList(int companyId)
        {
            return QueryExpectedPerformanceFlags(companyId, null);
        }

        [Trace]
        public PerformanceFlag GetExpectedPerformanceFlag(int companyId, int performanceFlagsId)
        {
            return QueryExpectedPerformanceFlags(companyId, performanceFlagsId).FirstOrDefault();
        }

        [Trace]
        public List<FiscalPeriod> GetFiscalPeriods(int companyId)
        {
            return QueryFiscalPeriod(companyId, null);
        }

        [Trace]
        public FiscalPeriod GetFiscalPeriod(int companyId, int fiscalPeriodId)
        {
            return QueryFiscalPeriod(companyId, fiscalPeriodId).FirstOrDefault();
        }

        [Trace]
        public TaxRateDriverDTO GetTaxRateDriver(int companyId)
        {
            var taxRateDriver = context.EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    .Where(x => x.COMPANYID == companyId && x.ENTITYID == 1)
                    .FirstOrDefault()?.ATTRIBUTEID;
            string taxRateDriverName = 
                taxRateDriver == null ? "Name" : 
                context.EMS_EQUITYHOLDER_ATTRIBUTE.Where(x => x.ID == taxRateDriver && x.COMPANYID == companyId).FirstOrDefault().ATTRIBUTENAME;

            var availableTaxRateDriver = context.EMS_EQUITYHOLDER_ATTRIBUTE
                    .Where(x => x.COMPANYID == companyId && x.ISTRACKED.ToUpper().Equals("Y") && x.DISABLE.ToUpper().Equals("N"))
                    .ToDictionary(x => x.ID, x => x.ATTRIBUTENAME);

            return new TaxRateDriverDTO()
            {
                TaxRateDriver = taxRateDriver,
                TaxRateDriverName = taxRateDriverName,
                AvailableTaxRateDriver = availableTaxRateDriver
            };
        }

        [Trace]
        public ISaveResult SetTaxRateDriver(int attributeId, int companyId, int userId)
        {
            var saveResult = new SaveResult();

            try
            {
                var attribute = context.EMS_EQUITYHOLDER_ATTRIBUTE
                    .FirstOrDefault(x => x.ID == attributeId && x.COMPANYID == companyId && x.ISTRACKED.ToUpper().Equals("Y") && x.DISABLE.ToUpper().Equals("N"));

                var existingDriver = context.EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING
                    .Where(x => x.COMPANYID == companyId)
                    .FirstOrDefault();

                var existingTaxEntityCodes = QueryTaxEntity(companyId, null);

                if (attribute == null)
                {
                    saveResult.Errors.Add("Selected Attribute is Invalid.");
                    return saveResult;
                }
                else
                {
                    var attributeValues = context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                        .Where(mapping => mapping.EQUITYHOLDERATTRIBUTEID == attributeId && mapping.COMPANYID == companyId)
                        .Select(mapping => new
                        {
                            DirectValue = mapping.EQUITYHOLDERATTRIBUTEVALUE,
                            FutureValues = mapping.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA
                                              .Select(future => future.EQUITYHOLDERATTRIBUTEVALUE),
                            HistoryValues = mapping.EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORIES
                                              .Select(history => history.EQUITYHOLDERATTRIBUTEVALUE)
                        })
                        .ToList()
                        .SelectMany(x =>
                            new[] { x.DirectValue }
                            .Concat(x.FutureValues)
                            .Concat(x.HistoryValues)
                        )
                        .Distinct()
                        .ToList();

                    foreach (var value in attributeValues)
                    {
                        var existingTaxEntityCode = existingTaxEntityCodes.FirstOrDefault(x => x.TaxEntityCode == value);
                        if (existingTaxEntityCode == null)
                        {
                            var taxEntityToAdd = new TaxEntity()
                            {
                                TaxEntityCode = value,
                                TaxEntityDescription = attribute.ATTRIBUTENAME,
                                CorporateDefault = false,
                                companyId = companyId,
                                LastModUserId = userId
                            };

                            SaveTaxEntity(taxEntityToAdd, companyId, true);
                        }
                        else
                        {
                            existingTaxEntityCode.TaxEntityDescription = attribute.ATTRIBUTENAME;

                            SaveTaxEntity(existingTaxEntityCode, companyId, false);
                        }
                    }
                }


                if (existingDriver == null)
                {
                    context.EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(new EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING()
                    {
                        ENTITYID = 1,
                        ATTRIBUTEID = attributeId,
                        COMPANYID = companyId,
                        LASTMODUSERID = userId,
                        LASTMODDATETIME = DateTime.Now
                    });
                }
                else
                {
                    existingDriver.ATTRIBUTEID = attributeId;
                    existingDriver.LASTMODUSERID = userId;
                    existingDriver.LASTMODDATETIME = DateTime.Now;
                }

                context.SaveChanges();

                var oracleParams = new[]
                {
                    new OracleParameter("in_company_id", OracleDbType.Decimal).Value = companyId,
                    new OracleParameter("in_lastmoduser_id", OracleDbType.Decimal).Value = userId
                };

                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "SP_UPDATE_EQUITYHOLDER_TAX_ENTITY(" +
                                                   "    in_company_id => :in_company_id," +
                                                   "    in_lastmoduser_id => :in_lastmoduser_id);" +
                                                   "END; "
                                                   , oracleParams);
            }
            catch (Exception ex)
            {
                saveResult.Errors.Add("Problem updating tax rate driver");
                Log.Error(ex, "Problem updating tax rate driver.");
            }

            return saveResult;
        }

        [Trace]
        public List<TaxEntity> GetTaxEntities(int companyId)
        {
            return QueryTaxEntity(companyId, null);
        }

        [Trace]
        public TaxEntity GetTaxEntity(int companyId, int taxEntityId)
        {
            return QueryTaxEntity(companyId, taxEntityId).FirstOrDefault();
        }

        [Trace]
        public TaxEntity GetTaxEntityByCode(int companyId, string taxEntityCode)
        {
            var taxEntities = new List<TaxEntity>();
            var predicate = PredicateBuilder.True<EMS_TAX_ENTITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.TAXENTITYCODE == taxEntityCode);
            
            var enities = context.EMS_TAX_ENTITIES.Where(predicate).AsExpandable().Select(
                x => new
                {
                    Id = x.TAXENTITYID,
                    Code = x.TAXENTITYCODE,
                    Description = x.TAXENTITYDESCRIPTION,
                    CorporateDefault = x.DEFAULTFLAG
                }
                );
            foreach (var entity in enities)
            {
                var taxEntity = new TaxEntity();
                taxEntity.Id = entity.Id.ToInt();
                taxEntity.TaxEntityCode = entity.Code;
                taxEntity.TaxEntityDescription = entity.Description;
                taxEntity.CorporateDefault = entity.CorporateDefault == "Y";
                taxEntities.Add(taxEntity);
            }

            return taxEntities.FirstOrDefault();
        }

        [Trace]
        public List<TaxEntityRate> GetTaxEntityRates(int taxEntityId)
        {
            return QueryTaxEntityRates(taxEntityId);
        }

        #region Forfeiture Percentage
        [Trace]
        public decimal CalculateStatisticalForfeitureExperiencePercentage(ForfeiturePercentage forfeiturePercentage, DateTime beginDate, int companyId)
        {
            var experienceGroupId = -1;
            var vestingPeriod = new decimal(-1);
            if (forfeiturePercentage.ExperienceGroup.Length > 0)
            {
                experienceGroupId = _reverseLookup.LookupUsingValue(forfeiturePercentage.ExperienceGroup,
                    LookupCategory.ExperienceGroup, true, companyId).Select(x => x.LOOKUPID).FirstOrDefault().ToInt();
            }

            if (forfeiturePercentage.VestingPeriod > 0)
            {
                vestingPeriod = forfeiturePercentage.VestingPeriod.ToDecimal();
            }
            var oracleParams = new[]
             {
                new OracleParameter("in_effectivedate",OracleDbType.Decimal).Value = forfeiturePercentage.AsOfDate,
                new OracleParameter("in_mindate",OracleDbType.Varchar2).Value = beginDate,
                new OracleParameter("in_companyid",OracleDbType.Decimal).Value = companyId,
                new OracleParameter("in_vestingperiod", OracleDbType.Decimal).Value = vestingPeriod,
                new OracleParameter("in_expgroupid",OracleDbType.Decimal).Value = experienceGroupId
            };

            var statisticalValue = new OracleParameter("out_statistical_value", OracleDbType.Decimal, ParameterDirection.Output);
            var sharesGranted = new OracleParameter("out_sharesgranted", OracleDbType.Decimal, ParameterDirection.Output);
            var sharesForfeited = new OracleParameter("out_sharesforfeited", OracleDbType.Decimal, ParameterDirection.Output);
            var sharesExpired = new OracleParameter("out_sharesexpired", OracleDbType.Decimal, ParameterDirection.Output);
            var optionsConsidered = new OracleParameter("out_optionsconsidered", OracleDbType.Decimal, ParameterDirection.Output);
            context.Database.ExecuteSqlCommand("BEGIN " +
                                               "SP_EMS_GET_STAT_FORFEITURE_PCT(" +
                                               "    in_effectivedate => :in_effectivedate," +
                                               "    in_mindate => :in_mindate," +
                                               "    in_companyid => :in_companyid," +
                                               "    out_statistical_value => :out_statistical_value," +
                                               "    out_sharesgranted => :out_sharesgranted," +
                                               "    out_sharesforfeited => :out_sharesforfeited," +
                                               "    out_sharesexpired => :out_sharesexpires," +
                                               "    out_optionsconsidered => :out_optionsconsidered);" +
                                               "END; "
                                               , oracleParams);
            return statisticalValue.Value?.ToDecimal() ?? new decimal(0);
        }

        [Trace]
        public ISaveResult SaveForfeiturePercentage(ForfeiturePercentage forfeiturePercentage, bool createNew)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            try
            {
                decimal experienceGroupLookupId =
                    _reverseLookup.LookupUsingValue(forfeiturePercentage.ExperienceGroup, LookupCategory.ExperienceGroup,
                        true, forfeiturePercentage.CompanyId).Select(x => (int)x.LOOKUPID).FirstOrDefault();
                var predicate = PredicateBuilder.True<EMS_FORFEITURE_EXP_PERCENTAGE>();
                string awardType;
                if (forfeiturePercentage.AwardType != null)
                {
                    awardType = awardTypeTranslator.TranslateAwardType(forfeiturePercentage.AwardType.Value,
                        "EMS_FORFEITURE_EXP_PERCENTAGE");
                }
                else
                {
                    awardType = "ALL";
                }
                predicate = predicate.And(x => x.COMPANYID == forfeiturePercentage.CompanyId
                                            && x.ASOFDATE == forfeiturePercentage.AsOfDate
                                            && x.AWARDTYPE == awardType);
                predicate = !string.IsNullOrEmpty(forfeiturePercentage.ExperienceGroup) ?
                            predicate.And(x => x.EXPERIENCEGROUPID == experienceGroupLookupId) :
                            predicate.And(x => x.ALLEXPERIENCEGROUPS == "Y");
                predicate = forfeiturePercentage.VestingPeriod > 0 ?
                            predicate.And(x => x.VESTINGYEARS == forfeiturePercentage.VestingPeriod) :
                            predicate.And(x => x.ALLVESTINGYEARS == "Y");
                if (!createNew)
                {
                    predicate = predicate.And(x => x.FORFEITUREEXPPCTID != forfeiturePercentage.Id);
                }

                var duplicateEntity = context.EMS_FORFEITURE_EXP_PERCENTAGES.AsExpandable().Where(predicate).ToList();
                if (duplicateEntity.Any())
                {
                    result.Errors.Add("Couldn't save record: The record you are trying to save already exists. You may only edit the existing record");
                }
                else
                {
                    result = PersistForfeiturePercentage(forfeiturePercentage, createNew);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Falied to save Forfeiture Experience Percentage: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Error during save operations");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteForfeiturePercentage(int forfeiturePercentageId, int companyId)
        {
            var saveResult = new SaveResult();
            var entity =
                context.EMS_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(
                    x => x.FORFEITUREEXPPCTID == forfeiturePercentageId && x.COMPANYID == companyId);

            if (entity == null)
            {
                saveResult.Errors.Add("Forfeiture percentage not associated with company.");
            }

            try
            {
                context.EMS_FORFEITURE_EXP_PERCENTAGES.Remove(entity);
                saveResult.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                saveResult.Errors.Add("Problem deleting forfeiture percentage");
                Log.Error(ex, "Error deleting forfeiture percentage.");
            }
            return saveResult;
        }

        [Trace]
        private SaveResult PersistForfeiturePercentage(ForfeiturePercentage forfeiturePercentage, bool createNew)
        {
            var saveResult = new SaveResult();
            var translator = new AwardEnumTranslator();
            var accountingEnumTranslator = new AccountingEnumTranslator();
            EMS_FORFEITURE_EXP_PERCENTAGE entity;
            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, forfeiturePercentage.CompanyId).Enabled;

            if (createNew)
            {
                entity = new EMS_FORFEITURE_EXP_PERCENTAGE();
                var key = context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_FORFEITURE_PCT.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
                entity.FORFEITUREEXPPCTID = key;
                entity.COMPANYID = forfeiturePercentage.CompanyId;
                saveResult.CreatedIds.Add(key);
                context.EMS_FORFEITURE_EXP_PERCENTAGES.Add(entity);
            }
            else
            {
                entity = context.EMS_FORFEITURE_EXP_PERCENTAGES.FirstOrDefault(x => x.COMPANYID == forfeiturePercentage.CompanyId
                    && x.FORFEITUREEXPPCTID == forfeiturePercentage.Id);

                if (entity == null)
                {
                    saveResult.Errors.Add("Can not find the Forfeiture Experience Percentage");
                    return saveResult;
                }
            }
            var experienceGroupId = _reverseLookup.LookupUsingValue(forfeiturePercentage.ExperienceGroup, LookupCategory.ExperienceGroup,
                    true, forfeiturePercentage.CompanyId).Select(x => x.LOOKUPID).FirstOrDefault();
            if (experienceGroupId > 0)
            {
                entity.EXPERIENCEGROUPID = experienceGroupId;
            }

            entity.VESTINGYEARS = forfeiturePercentage.VestingPeriod;
            entity.AWARDTYPE = forfeiturePercentage.AwardType != null ? translator.TranslateAwardType(forfeiturePercentage.AwardType.Value, "EMS_FORFEITURE_EXP_PERCENTAGE") : "ALL";
            entity.FORFEITUREPCT = forfeiturePercentage.ForfeitureExperiencePercentage;
            entity.STATISTICALFORFEITUREPCT = forfeiturePercentage.StatisticalForfeitureExperiencePercentage;
            entity.ALLEXPERIENCEGROUPS = experienceGroupId == 0 ? "Y" : "N";
            entity.ALLVESTINGYEARS = forfeiturePercentage.VestingPeriod == null ? "Y" : "N";
            entity.ASOFDATE = forfeiturePercentage.AsOfDate;
            entity.METRICNUMBER = forfeiturePercentage.MetricNumber;
            entity.VESTINGDATE = forfeiturePercentage.VestingDate;

            if (isPerformanceHybridEnabled)
                entity.FORFEITUREMETHOD = accountingEnumTranslator.TranslateForfeitureMethod(forfeiturePercentage.ForfeitureMethod);

            try
            {
                saveResult.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save foreiture percentage");
                saveResult.Errors.Add("Failed to save forfeiture percentage");
            }
            return saveResult;
        }

        [Trace]
        private List<ForfeiturePercentage> QueryForfeiturePercentages(int companyId, int? forfeiturePercentageId)
        {
            var predicate = PredicateBuilder.True<EMS_FORFEITURE_EXP_PERCENTAGE>();
            var awardTypeTranslator = new AwardEnumTranslator();
            var accountingEnumTranslator = new AccountingEnumTranslator();
            var forfeiturePercentages = new List<ForfeiturePercentage>();

            predicate = predicate.And(x => x.COMPANYID == companyId);
            predicate = predicate.And(x => x.AWARDID == null);
            if (forfeiturePercentageId.HasValue)
            {
                predicate = predicate.And(x => x.FORFEITUREEXPPCTID == forfeiturePercentageId.Value);
            }
            var entities = context.EMS_FORFEITURE_EXP_PERCENTAGES.AsExpandable().Where(predicate).Select(
                x => new
                {
                    forfeiturePercentageId = x.FORFEITUREEXPPCTID,
                    ExperienceGroup = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXPERIENCEGROUPID).Select(y => y.VALUE),
                    AllExperienceGroups = x.ALLEXPERIENCEGROUPS,
                    VestingYears = x.VESTINGYEARS,
                    AwardType = x.AWARDTYPE,
                    AsOfDate = x.ASOFDATE,
                    ForfeitureExperiencePercentage = x.FORFEITUREPCT,
                    StatisticalForfeitureExperiencePercentage = x.STATISTICALFORFEITUREPCT,
                    ForfeitureMethod = x.FORFEITUREMETHOD,
                    MetricNumber = x.METRICNUMBER,
                    VestingDate = x.VESTINGDATE
                }
            );

            foreach (var entity in entities.ToList())
            {
                var forfeiturePercentage = new ForfeiturePercentage();
                forfeiturePercentage.Id = entity.forfeiturePercentageId.ToInt();
                forfeiturePercentage.ExperienceGroup = entity.AllExperienceGroups == "Y" ? null : entity.ExperienceGroup.ToList().FirstOrDefault();
                forfeiturePercentage.VestingPeriod = entity.VestingYears?.ToDecimal();
                forfeiturePercentage.AwardType = entity.AwardType == "ALL" ? (AwardType?)null : awardTypeTranslator.TranslateAwardType(entity.AwardType);
                forfeiturePercentage.AsOfDate = entity.AsOfDate;
                forfeiturePercentage.ForfeitureExperiencePercentage = entity.ForfeitureExperiencePercentage.ToDecimal();
                forfeiturePercentage.StatisticalForfeitureExperiencePercentage = entity.StatisticalForfeitureExperiencePercentage.ToDecimal();
                forfeiturePercentage.ForfeitureMethod = accountingEnumTranslator.TranslateForfeitureMethod(entity.ForfeitureMethod);
                forfeiturePercentage.IsPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
                forfeiturePercentage.MetricNumber = entity.MetricNumber;                
                forfeiturePercentage.VestingDate = entity.VestingDate;
                forfeiturePercentages.Add(forfeiturePercentage);
            }

            return forfeiturePercentages.ToList();
        }

        #endregion

        #region Pricing Term Expected Life
        [Trace]
        public ISaveResult SavePricingTermExpectedLife(PricingTermExpectedLife expectedLife, int userId)
        {
            var result = new SaveResult();
            try
            {
                decimal? experienceGroupId =
                    _reverseLookup.LookupUsingValue(expectedLife.ExperienceGroup, LookupCategory.ExperienceGroup,
                        true,
                        expectedLife.CompanyId).Select(x => x.LOOKUPID).FirstOrDefault();
                var entity =
                    context.EMS_OPTION_EXPECTED_LIVES.FirstOrDefault(x => x.COMPANYID == expectedLife.CompanyId && x.ASOFDATE == expectedLife.AsOfDate
                        && x.ACCOUNTINGSTANDARD == expectedLife.AccountingStandard
                        && x.VESTINGYEARS == expectedLife.VestingYears && x.EXPERIENCEGROUPID == (experienceGroupId == 0 ? null : experienceGroupId));

                if (entity != null && entity.OPTIONEXPECTEDLIFEID != expectedLife.Id)
                {
                    result.Errors.Add("Couldn't save record: The record you're trying to save already exists. You may only edit the existing record.");
                }
                else
                {
                    result = PersistExpectedLives(expectedLife, userId);
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error creating PricingTermExpectedLife");
                Log.Error(ex, "Error creating Pricing Term Expected Life");
            }

            return result;
        }

        [Trace]
        private SaveResult PersistExpectedLives(PricingTermExpectedLife expectedLife, int userId)
        {
            var result = new SaveResult();
            var createNew = expectedLife.Id == 0;
            EMS_OPTION_EXPECTED_LIFE entity;

            int? experienceGroupId =
                _reverseLookup.LookupUsingValue(expectedLife.ExperienceGroup, LookupCategory.ExperienceGroup,
                    true,
                    expectedLife.CompanyId).Select(x => x.LOOKUPID).FirstOrDefault().ToInt();
            if (createNew)
            {
                entity = new EMS_OPTION_EXPECTED_LIFE();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_OPTION_EXPLIFE.NEXTVAL FROM DUAL").FirstOrDefault();
                entity.OPTIONEXPECTEDLIFEID = key.ToInt();
                entity.COMPANYID = expectedLife.CompanyId;
                result.CreatedIds.Add(key.ToInt());
            }
            else
            {
                entity = context.EMS_OPTION_EXPECTED_LIVES.FirstOrDefault(x => x.OPTIONEXPECTEDLIFEID == expectedLife.Id);
                if (entity == null)
                {
                    result.Errors.Add("Could not find the record to update.");
                    return result;
                }
            }

            if (string.IsNullOrEmpty(expectedLife.ExperienceGroup))
            {
                entity.ALLEXPERIENCEGROUPS = "Y";
            }
            else
            {
                entity.EXPERIENCEGROUPID = experienceGroupId;
            }
            entity.ASOFDATE = expectedLife.AsOfDate;
            entity.ACCOUNTINGSTANDARD = expectedLife.AccountingStandard;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            if (expectedLife.VestingYears == null)  // we get null if user leaves the default all selected
            {
                entity.ALLVESTINGYEARS = "Y";
                entity.DAYSAFTERVESTFLAG = expectedLife.DaysAfterVest != null ? "Y" : null;
                if (expectedLife.DaysAfterVest == null)
                {
                    entity.EXPECTEDLIFE = expectedLife.ExpectedLife;
                    entity.DAYSAFTERVEST = null;
                }
                else if (expectedLife.ExpectedLife == null)
                {
                    entity.EXPECTEDLIFE = null;
                    entity.DAYSAFTERVEST = expectedLife.DaysAfterVest;
                }
            }
            else
            {
                entity.ALLVESTINGYEARS = "N";
                entity.VESTINGYEARS = expectedLife.VestingYears;
                entity.DAYSAFTERVESTFLAG = null;
                entity.DAYSAFTERVEST = null;
                entity.EXPECTEDLIFE = expectedLife.ExpectedLife;
            }

            try
            {
                if (createNew)
                {
                    context.EMS_OPTION_EXPECTED_LIVES.Add(entity);
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unable to save changes to option expected life");
                result.AddError("Unable to save changes to option expected life.");
            }
            return result;
        }

        [Trace]
        private void DeleteExistingExpectedLifeValues(PricingTermExpectedLife ExpectedLife, bool deleteVestingYear)
        {
            var predicate = PredicateBuilder.True<EMS_OPTION_EXPECTED_LIFE>();
            predicate = predicate.And(x => x.COMPANYID == ExpectedLife.CompanyId && x.ASOFDATE == ExpectedLife.AsOfDate);
            if (deleteVestingYear)
            {
                predicate = predicate.And(x => x.ALLVESTINGYEARS == "Y");
            }
            if (string.IsNullOrEmpty(ExpectedLife.ExperienceGroup))
            {
                predicate = predicate.And(x => x.ALLEXPERIENCEGROUPS == "Y");
            }
            else
            {
                var expGroupId =
                    _reverseLookup.LookupUsingValue(ExpectedLife.ExperienceGroup, LookupCategory.ExperienceGroup,
                        true, ExpectedLife.CompanyId).Select(x => x.LOOKUPID).FirstOrDefault().ToInt();
                predicate = predicate.And(x => x.EXPERIENCEGROUPID == expGroupId);
            }

            predicate.And(x => x.COMPANYID == ExpectedLife.CompanyId);
            predicate.And(x => x.ASOFDATE == ExpectedLife.AsOfDate);
            var entities = context.EMS_OPTION_EXPECTED_LIVES.AsExpandable().Where(predicate);
            context.EMS_OPTION_EXPECTED_LIVES.RemoveRange(entities);
            try
            {
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error occured");
            }

        }

        [Trace]
        public ISaveResult DeletePricingTermExpectedLife(int expectedLifeId)
        {
            var result = new SaveResult();
            var entity = context.EMS_OPTION_EXPECTED_LIVES.FirstOrDefault(x => x.OPTIONEXPECTEDLIFEID == expectedLifeId);
            if (entity == null)
            {
                result.Errors.Add("Could not find Pricing Term Expected Life to delete");
                return result;
            }
            try
            {
                context.EMS_OPTION_EXPECTED_LIVES.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while trying to delete Pricing term expected life");
                Log.Error(ex, "Database error while trying to delete Pricing term expected life.");
            }
            return result;
        }

        [Trace]
        private List<PricingTermExpectedLife> QueryExpectedLives(int companyId, int? expectedLifeId)
        {
            var expectedLives = new List<PricingTermExpectedLife>();
            var predicate = PredicateBuilder.True<EMS_OPTION_EXPECTED_LIFE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (expectedLifeId.HasValue)
            {
                predicate = predicate.And(x => x.OPTIONEXPECTEDLIFEID == expectedLifeId.Value);
            }

            var entities = context.EMS_OPTION_EXPECTED_LIVES.AsExpandable().Where(predicate).Select(
                    x => new
                    {
                        ExpectedLifeId = x.OPTIONEXPECTEDLIFEID,
                        ExperienceGroup = context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPID == x.EXPERIENCEGROUPID).Select(y => y.VALUE).ToList().FirstOrDefault(),
                        VestingYears = x.VESTINGYEARS,
                        AsOfDate = x.ASOFDATE,
                        AllVestingYears = x.ALLVESTINGYEARS == "Y",
                        DaysAfterVestFlag = x.DAYSAFTERVESTFLAG == "Y",
                        DaysAfterVest = x.DAYSAFTERVEST,
                        ExpectedLife = x.EXPECTEDLIFE,
                        StatisticalExpectedLife = x.STATISTICALEXPECTEDLIFEFACTOR,
                        AccountingStandard = x.ACCOUNTINGSTANDARD
                    }
                ).ToList();

            foreach (var entity in entities.ToList())
            {
                var expectedLife = new PricingTermExpectedLife();
                expectedLife.Id = entity.ExpectedLifeId.ToInt();
                expectedLife.ExperienceGroup = entity.ExperienceGroup;
                expectedLife.VestingYears = entity.VestingYears;
                expectedLife.AsOfDate = entity.AsOfDate;
                expectedLife.DaysAfterVest = entity.DaysAfterVest;
                expectedLife.ExpectedLife = entity.ExpectedLife;
                expectedLife.AccountingStandard = entity.AccountingStandard;

                expectedLives.Add(expectedLife);
            }
            return expectedLives.ToList();
        }

        [Trace]
        private List<ExpectedLifeVestingSchedule> GetExpectedLifeVestingSchedules(int companyId, DateTime asOfDate, int? expectedLifeId, decimal? experienceGroupId)
        {
            var expectedLifeVestingSchedulesList = new List<ExpectedLifeVestingSchedule>();
            var predicate1 = PredicateBuilder.True<BS__EMS_VESTING_SCHEDULE>();
            var predicate2 = PredicateBuilder.True<EMS_OPTION_EXPECTED_LIFE>();
            var predicate3 = PredicateBuilder.True<BS__EMS_VESTING_TEMPLATE>();
            predicate3 = predicate3.And(x => x.COMPANYID == companyId);
            var entities = context.BS__EMS_VESTING_TEMPLATES.AsExpandable().Where(predicate3).Select(x => new { VestingYears = x.VESTINGYEARS }).Distinct();
            predicate1 = predicate1.And(x => x.VESTINGYEARS != null && x.COMPANYID == companyId);
            predicate1 = predicate1.And(
                x => x.ASOFDATE ==
                    context.BS__EMS_VESTING_SCHEDULES.Where(y => y.VESTINGSCHEDULEID == x.VESTINGSCHEDULEID).Select(y => y.ASOFDATE).Min());

            entities = entities.Union(context.BS__EMS_VESTING_SCHEDULES.Where(predicate1).Select(x => new { VestingYears = x.VESTINGYEARS }).Distinct());


            if (expectedLifeId.HasValue)
            {
                predicate2 = predicate2.And(x => x.OPTIONEXPECTEDLIFEID == expectedLifeId.Value);
                entities = entities.Union(context.EMS_OPTION_EXPECTED_LIVES.AsExpandable().Where(predicate2).Select(x => new { VestingYears = x.VESTINGYEARS }).Distinct());
            }

            foreach (var entity in entities.ToList())
            {
                var predicate = PredicateBuilder.True<EMS_OPTION_EXPECTED_LIFE>();
                var vestingSchedule = new ExpectedLifeVestingSchedule();
                vestingSchedule.VestingYears = entity.VestingYears.ToDecimal();
                predicate = predicate.And(
                    x =>
                        x.COMPANYID == companyId &&
                        x.ASOFDATE == asOfDate &&
                        x.VESTINGYEARS == vestingSchedule.VestingYears);
                if (experienceGroupId.HasValue)
                {
                    predicate = predicate.And(x => x.EXPERIENCEGROUPID == experienceGroupId.Value);
                }

                var expectedLifeValue = context.EMS_OPTION_EXPECTED_LIVES.AsExpandable().Where(predicate).Select(x => x.EXPECTEDLIFE).FirstOrDefault().ToDecimal();
                vestingSchedule.ExpectedLife = expectedLifeValue;
                expectedLifeVestingSchedulesList.Add(vestingSchedule);
            }
            return expectedLifeVestingSchedulesList;
        }

        #endregion

        #region Dividend Rates
        [Trace]
        public ISaveResult SaveDividendRate(DividendRate dividendRate, bool createNew)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.BS__EMS_DIVIDENDS.FirstOrDefault(x => x.DIVIDENDDATE == dividendRate.AsOfDate && x.SECURITYID == dividendRate.SecurityId
                                                            && x.ACCOUNTINGSTANDARD == dividendRate.AccountingStandard);

                if (entity != null && createNew)
                {
                    result.Errors.Add("Couldn't save record: The record you're trying to save already exists. You may only edit the existing record.");
                }
                else
                {
                    if (entity == null)
                    {
                        entity = new BS__EMS_DIVIDEND();
                        context.BS__EMS_DIVIDENDS.Add(entity);
                        entity.SECURITYID = dividendRate.SecurityId;
                    }
                    entity.DIVIDENDDATE = dividendRate.AsOfDate;
                    entity.DIVIDENDRATE = dividendRate.Rate;
                    entity.ACCOUNTINGSTANDARD = dividendRate.AccountingStandard;
                    result.RecordsChanged = context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Problem saving dividend rate: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Problem saving dividend rate.");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteDividendRate(int securityId, DateTime asOfDate, string accountingStandard)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.BS__EMS_DIVIDENDS.FirstOrDefault(x => x.SECURITYID == securityId && x.DIVIDENDDATE == asOfDate
                                                                                                      && x.ACCOUNTINGSTANDARD == accountingStandard);
                if (entity != null)
                {
                    context.BS__EMS_DIVIDENDS.Remove(entity);
                    result.RecordsChanged = context.SaveChanges();
                }
                else
                {
                    result.Errors.Add("Could not find record to delete");
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting record.");
                result.Errors.Add("error deleting record.");
            }
            return result;
        }

        [Trace]
        private List<DividendRate> QueryDividendRates(int companyId)
        {
            var dividendRates = new List<DividendRate>();
            var entities = context.BS__EMS_DIVIDENDS.Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(
                    x => new
                    {
                        SecurityId = x.SECURITYID,
                        AsOfDate = x.DIVIDENDDATE,
                        Rate = x.DIVIDENDRATE,
                        SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                        AccountingStandard = x.ACCOUNTINGSTANDARD,
                    }
                );

            foreach (var entity in entities.ToList())
            {
                var dividendRate = new DividendRate();
                dividendRate.SecurityId = entity.SecurityId.ToInt();
                dividendRate.SecurityName = entity.SecurityName;
                dividendRate.AsOfDate = entity.AsOfDate;
                dividendRate.Rate = entity.Rate.ToDecimal();
                dividendRate.AccountingStandard = entity.AccountingStandard;
                dividendRates.Add(dividendRate);
            }
            return dividendRates;
        }
        #endregion

        #region Volatility Rates
        [Trace]
        public ISaveResult SaveVolatilityRate(VolatilityRate volatilityRate, bool createFlag)
        {
            var result = new SaveResult();
            var predicate = PredicateBuilder.True<EMS_VOLATILITY_RATE>();
            try
            {

                predicate =
                    predicate.And(
                        x => x.SECURITYID == volatilityRate.SecurityId && x.VOLATILITYDATE == volatilityRate.EffectiveDate
                        && x.ACCOUNTINGSTANDARD == volatilityRate.AccountingStandard);
                if (volatilityRate.ExpectedTerm > 0)
                {
                    predicate = predicate.And(x => x.EXPECTEDLIFE == volatilityRate.ExpectedTerm);
                }
                else
                {
                    predicate = predicate.And(x => x.ALLEXPECTEDLIVES == (volatilityRate.AllExpectedTerms ? "Y" : "N"));
                }

                var entity = context.EMS_VOLATILITY_RATES.AsExpandable().FirstOrDefault(predicate);
                if (entity != null && entity.VOLATILITYRATEID != volatilityRate.Id)
                {
                    result.Errors.Add("Couldn't save record: The record you're trying to save already exists. You may only edit the existing record.");
                }
                else
                {
                    result = PersistVolatilityRate(volatilityRate, createFlag);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Problem saving record.");
                result.Errors.Add("Problem saving record.");
            }
            return result;
        }

        [Trace]
        public ISaveResult DeleteVolatilityRate(int volatilityRateId)
        {
            var result = new SaveResult();
            try
            {
                var entity = context.EMS_VOLATILITY_RATES.FirstOrDefault(x => x.VOLATILITYRATEID == volatilityRateId);
                if (entity == null)
                {
                    result.Errors.Add("Could not find volatility rate to delete");
                }
                else
                {
                    context.EMS_VOLATILITY_RATES.Remove(entity);
                    result.RecordsChanged += context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add("Problem deleting record." + ex);
            }
            return result;
        }

        [Trace]
        private SaveResult PersistVolatilityRate(VolatilityRate volatilityRate, bool createNew)
        {
            var result = new SaveResult();
            EMS_VOLATILITY_RATE entity;
            if (createNew)
            {
                entity = new EMS_VOLATILITY_RATE();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_VOLATILITY_RATE.NEXTVAL FROM DUAL").FirstOrDefault();
                result.CreatedIds.Add(key.ToInt());
                entity.VOLATILITYRATEID = key.ToInt();
            }
            else
            {
                entity = context.EMS_VOLATILITY_RATES.FirstOrDefault(x => x.VOLATILITYRATEID == volatilityRate.Id);
                if (entity == null)
                {
                    result.Errors.Add("Could not find the record to update.");
                    return result;
                }
            }
            entity.SECURITYID = volatilityRate.SecurityId;
            entity.EXPECTEDLIFE = volatilityRate.ExpectedTerm;
            entity.VOLATILITYDATE = volatilityRate.EffectiveDate;
            entity.VOLATILITYRATE = volatilityRate.Rate;
            entity.ALLEXPECTEDLIVES = volatilityRate.AllExpectedTerms ? "Y" : "N";
            entity.STATISTICALVOLATILITYRATE = volatilityRate.StatisticalVolatilityRate;
            entity.ACCOUNTINGSTANDARD = volatilityRate.AccountingStandard;
            if (createNew)
            {
                context.EMS_VOLATILITY_RATES.Add(entity);
            }
            result.RecordsChanged = context.SaveChanges();
            return result;
        }

        public ICalculationResult CalculateStatisticalVolatilityRate(StatisticalVolatilityRateCalculationValues values)
        {
            // clear blackout date from global temp table
            var result = new StatisticalVolatilityCalculationResult();
            context.Database.ExecuteSqlCommand("delete from ems_temp_volatility_excl_dates");
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();
                foreach (var date in values.BlackOutDates)
                {
                    var date_value = new OracleParameter("blackdate", date);
                    var CommandText = "INSERT INTO ems_temp_volatility_excl_dates(blackdate) VALUES(:blackdate)";
                    var command = new OracleCommand(CommandText, conn);
                    command.Parameters.Add(date_value);
                    command.ExecuteNonQuery();
                }
                if (values.BeginDate == null && values.YearsBeforeAsOfDate > 0 && values.AsOfDate.HasValue)
                {
                    values.BeginDate = values.AsOfDate.Value.AddYears(0 - values.YearsBeforeAsOfDate);
                }

                var out_statistical_value = new OracleParameter("out_statistical_value", OracleDbType.Decimal, ParameterDirection.Output);
                var out_totalprices = new OracleParameter("out_totalprices", OracleDbType.Decimal, ParameterDirection.Output);
                var out_avgprice = new OracleParameter("out_avgprice", OracleDbType.Decimal, ParameterDirection.Output);
                var in_effectivedate = new OracleParameter("in_effectivedate", values.AsOfDate);
                var in_mindate = new OracleParameter("in_mindate", values.BeginDate);
                var in_securityid = new OracleParameter("in_securityid", values.SecurityId);
                var parameters = new object[] { out_statistical_value, out_totalprices, out_avgprice, in_effectivedate, in_mindate, in_securityid };
                try
                {

                    context.Database.ExecuteSqlCommand("BEGIN SP_EMS_GET_STAT_VOLATILITYRATE(" +
                                                       "out_statistical_value => :out_statistical_value," +
                                                       "out_totalprices => :out_totalprices," +
                                                       "out_avgprice => :out_avgprice," +
                                                       "in_effectivedate => :in_effectivedate," +
                                                       "in_mindate => :in_mindate," +
                                                       "in_securityid => :in_securityid); END;", parameters);
                    result.CalculatedValue = out_statistical_value.Value.ToDecimal();
                    result.AveragePrice = out_avgprice.Value.ToDecimal();
                    result.NumberOfPricesConsidered = out_totalprices.Value.ToInt();
                    var endDateParam = new OracleParameter("enddate", values.AsOfDate);
                    var securityIdParam = new OracleParameter("securityid", values.SecurityId);
                    var beginDateParam = new OracleParameter("begindate", values.BeginDate);
                    parameters = new object[] { securityIdParam, beginDateParam, endDateParam };
                    var command = new StringBuilder();
                    command.Append(
                        "SELECT PRICEDATE, PRICE, PREVPRICE, TRUNC((PRICE * 100 / PREVPRICE), 6) AS PECENT_DIFFERENCE ");
                    command.Append(
                        "FROM (SELECT PRICEDATE, MARKETPRICE AS PRICE, LAG(MARKETPRICE) OVER (ORDER BY PRICEDATE) AS PREVPRICE ");
                    command.Append("FROM BS__EMS_SECURITY_MARKET_PRICE WHERE SECURITYID = :securityid");
                    command.Append(
                        " AND PRICEDATE BETWEEN :begindate AND :enddate AND PRICEDATE NOT IN (SELECT BLACKDATE FROM EMS_TEMP_VOLATILITY_EXCL_DATES))");

                    using (var cmd = new OracleCommand(command.ToString(), conn))
                    {
                        cmd.Parameters.AddRange(parameters);
                        var pricingDetails = new List<StatisticalVolatilityRatePricingDetails>();
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                while (reader.Read())
                                {
                                    var pricingDetail = new StatisticalVolatilityRatePricingDetails();
                                    pricingDetail.PriceDate = reader["PRICEDATE"].ToDateTime();
                                    pricingDetail.Price = reader["PRICE"]?.ToDecimal();
                                    pricingDetail.PreviousPrice = reader["PREVPRICE"]?.ToDecimal();
                                    pricingDetail.PercentDifference = reader["PECENT_DIFFERENCE"]?.ToDecimal();
                                    pricingDetails.Add(pricingDetail);
                                }
                            }
                        }
                        result.PricingDetails = pricingDetails;
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error calculation statistical value.");
                    result.Errors.Add("Error calculating statistical value.");
                }
                conn.Close();
            }

            return result;
        }

        [Trace]
        private List<VolatilityRate> QueryVolatilityRates(int companyId, DateTime? asOfDate)
        {
            var volatilityRates = new List<VolatilityRate>();
            var predicate = PredicateBuilder.True<EMS_VOLATILITY_RATE>();
            predicate = predicate.And(x => x.BS__EMS_SECURITIES.COMPANYID == companyId);
            if (asOfDate.HasValue)
            {
                predicate = predicate.And(x => x.VOLATILITYDATE == asOfDate);
            }

            var entities = context.EMS_VOLATILITY_RATES.AsExpandable().Where(predicate).Select(
                    x => new
                    {
                        Id = x.VOLATILITYRATEID,
                        SecurityId = x.SECURITYID,
                        EffectiveDate = x.VOLATILITYDATE,
                        AllExpectedLives = x.ALLEXPECTEDLIVES,
                        ExpectedLife = x.EXPECTEDLIFE,
                        VolatilityRate = x.VOLATILITYRATE,
                        StatisticalVolatilityRate = x.STATISTICALVOLATILITYRATE,
                        SecurityName = x.BS__EMS_SECURITIES.SECURITYNAME,
                        AccountingStandard = x.ACCOUNTINGSTANDARD
                    }
                );

            foreach (var entity in entities.ToList())
            {
                var volatilityRate = new VolatilityRate();
                volatilityRate.Id = entity.Id.ToInt();
                volatilityRate.SecurityId = entity.SecurityId.ToDecimal();
                volatilityRate.SecurityName = entity.SecurityName;
                volatilityRate.EffectiveDate = entity.EffectiveDate;
                volatilityRate.AllExpectedTerms = entity.AllExpectedLives == "Y";
                volatilityRate.ExpectedTerm = entity.ExpectedLife;
                volatilityRate.Rate = entity.VolatilityRate.ToDecimal();
                volatilityRate.StatisticalVolatilityRate = entity.StatisticalVolatilityRate;
                volatilityRate.AccountingStandard = entity.AccountingStandard;
                volatilityRates.Add(volatilityRate);
            }
            return volatilityRates.ToList();
        }
        #endregion

        #region Peer Group Volatility

        [Trace]
        public List<PeerGroupProfile> GetPeerGroupProfile(int companyId)
        {
            UpdateProfileTickerExchanges(companyId);
            UpdateCalcTickerExchanges(companyId);

            var peerGroupProfile = new List<PeerGroupProfile>();
            var entities =
                context.EMS_PEER_GROUP_PROFILES.Where(x => x.COMPANYID == companyId)
                    .Join(context.EMS_PEER_GROUP_TICKERS, pgp => pgp.PEERGROUPTICKERID, pgt => pgt.PEERGROUPTICKERID,
                        (pgp, pgt) => new { EMS_PEER_GROUP_PROFILE = pgp, EMS_PEER_GROUP_TICKERS = pgt })
                    .Select(x => new
                    {
                        PeerGroupProfileId = x.EMS_PEER_GROUP_PROFILE.PEERGROUPPROFILEID,
                        PeerGroupTickerId = x.EMS_PEER_GROUP_TICKERS.PEERGROUPTICKERID,
                        TickerSymbol = x.EMS_PEER_GROUP_TICKERS.TICKERSYMBOL,
                        TickerName = x.EMS_PEER_GROUP_TICKERS.TICKERNAME,
                        XIExchangeID = x.EMS_PEER_GROUP_TICKERS.XIEXCHANGEID,
                        WeightingPercent = x.EMS_PEER_GROUP_PROFILE.TICKERWEIGHTINGPERCENT
                    });

            foreach (var entity in entities.ToList())
            {
                var profile = new PeerGroupProfile();
                var ticker = new PeerGroupCalcTicker();
                ticker.PeerGroupTickerId = entity.PeerGroupTickerId.ToInt();
                ticker.TickerName = entity.TickerName;
                ticker.TickerSymbol = entity.TickerSymbol;
                ticker.XIExchangeID = entity.XIExchangeID;

                ticker.StockExchange =
                    context.EMS_STOCK_EXCHANGES.Where(
                        x => x.XIEXCHANGEID == entity.XIExchangeID)
                        .Select(x => x.NAME).FirstOrDefault();

                ticker.PeerGroupProfileId = entity.PeerGroupProfileId.ToInt();
                ticker.TickerWeightingPercent = entity.WeightingPercent;
                profile.Id = entity.PeerGroupProfileId.ToInt();
                profile.PeerGroupCalcTicker = ticker;
                peerGroupProfile.Add(profile);
            }

            return peerGroupProfile;
        }

        [Trace]
        public ISaveResult AddProfileTicker(string newTickerSymbol, string newXIExchangeId, int companyId, int userId)
        {
            var result = new SaveResult();
            var peerGroupProfile = GetPeerGroupProfile(companyId);

            if (peerGroupProfile.Count >= 100)
            {
                result.Errors.Add("Cannot have more than 100 ticker symbols in profile.");
                return result;
            }

            // uppercase ticker and exchange
            newTickerSymbol = newTickerSymbol.ToUpper().Trim();
            newXIExchangeId = newXIExchangeId.ToUpper().Trim();

            // user wants to find best stock exchange 
            if (newXIExchangeId == "FIND")
                newXIExchangeId = null;

            var tickerExchange = _xignite.GetTickerExchange(newTickerSymbol, newXIExchangeId);

            if (tickerExchange == null)
            {
                var message = newXIExchangeId == null
                    ? "Ticker symbol not valid."
                    : "Ticker symbol not valid for selected exchange.";
                result.Errors.Add(message);
                return result;
            }

            var tickerSymbol = _xignite.Combine(tickerExchange.TickerSymbol, tickerExchange.XIExchangeID);

            //check if ticker is already in the list
            if (peerGroupProfile.Any(x => _xignite.Combine(x.PeerGroupCalcTicker.TickerSymbol, x.PeerGroupCalcTicker.XIExchangeID) == tickerSymbol))
            {
                result.Errors.Add("Already have this ticker/exchange in list");
                return result;
            }

            // Add ticker to profile
            var parameters = new[]
            {
                new OracleParameter("InCompanyId", OracleDbType.Varchar2).Value = companyId,
                new OracleParameter("InTickerSymbol", OracleDbType.Varchar2).Value = tickerSymbol,
                new OracleParameter("InTickerName", OracleDbType.Varchar2).Value = tickerExchange.SecurityName,
                new OracleParameter("InUserId", OracleDbType.Varchar2).Value = userId
            };
            try
            {
                context.Database.ExecuteSqlCommand(
                    "BEGIN " +
                    "pkg_ems_peer_group_volatility.AddProfileTicker(" +
                    "InCompanyId => :InCompanyId, " +
                    "InTickerSymbol => :InTickerSymbol, " +
                    "InTickerName => :InTickerName, " +
                    "InUserId => :InUserId); END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error adding ticker to profile.");
                result.Errors.Add("Error adding ticker to profile.");
            }

            result.RecordsChanged = 1;
            return result;
        }

        [Trace]
        public ISaveResult RemoveTicker(int companyId, int peerGroupTickerId)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("InCompanyId", OracleDbType.Int32).Value = companyId,
                new OracleParameter("InTickerId", OracleDbType.Int32).Value = peerGroupTickerId
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_peer_group_volatility.RemoveProfileTicker(" +
                                                   "InCompanyId => :InCompanyId, " +
                                                   "InTickerId => :InTickerId); END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error creating calculation.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error creating calculation.");
                return result;
            }
            return result;
        }

        [Trace]
        private void UpdateProfileTickerExchanges(int companyId)
        {
            var p1 = new OracleParameter("companyid", companyId);
            object[] parameters = { p1 };

            const string sql =
                    @"select pgt.TickerSymbol, pgt.PeerGroupTickerID
                        from ems_peer_group_profile pgp, ems_peer_group_tickers pgt, ems_stock_exchange x
                    where pgp.companyid =:companyid
                        and pgp.PeerGroupTickerID = pgt.PeerGroupTickerID
                        and pgt.xiexchangeid = x.xiexchangeid(+)
                        and x.xiexchangeid is null";

            var results = context.Database.SqlQuery<StockExchange.PeerGroupTicker>(sql, parameters);

            foreach (var record in results)
                UdateTickerExchange(record.TickerSymbol, (int)record.PeerGroupTickerID);
        }

        [Trace]
        private void UpdateCalcTickerExchanges(int companyId)
        {
            var p1 = new OracleParameter("companyid", companyId);
            object[] parameters = { p1 };

            const string sql =
                    @"select t.tickersymbol, t.peergrouptickerid
                        from ems_peer_group_tickers t, ems_stock_exchange x
                       where peergrouptickerid in (select peergrouptickerid from EMS_PEER_GRP_CALC_TICKERS
                                                    where peergroupvolcalcid in 
                                                    (select peergroupvolcalcid from ems_peer_group_vol_calc
                                                      where companyid = :companyid))
                         and t.xiexchangeid = x.xiexchangeid (+)
                         and x.xiexchangeid is null";

            var results = context.Database.SqlQuery<StockExchange.PeerGroupTicker>(sql, parameters);

            foreach (var record in results)
                UdateTickerExchange(record.TickerSymbol, (int)record.PeerGroupTickerID);
        }

        [Trace]
        private void UdateTickerExchange(string tickerSymbol, int peerGroupTickerID)
        {
            var securityName = string.Empty;
            var xiExchangeID = string.Empty;
            var marketName = string.Empty;

            FormatTickerAndExchange(ref tickerSymbol, ref xiExchangeID, marketName);

            var originalExchangeID = xiExchangeID;

            if (_xignite.IsTickerSymbolValid(tickerSymbol, xiExchangeID, ref securityName, ref marketName))
            {
                FormatTickerAndExchange(ref tickerSymbol, ref xiExchangeID, marketName);

                var tickerExchanges = GetTickerExchanges(tickerSymbol, securityName, marketName);

                if (tickerExchanges != null && tickerExchanges.Count > 0)
                {
                    var tickx = tickerExchanges[0];
                    tickerSymbol = System.Convert.ToString(tickx.TickerSymbol);
                    xiExchangeID = System.Convert.ToString(tickx.XIExchangeID);
                }

                var sql = @"select peergrouptickerid, tickersymbol
                              from ems_peer_group_tickers
                             where tickersymbol = :tickersymbol
                               and xiexchangeid = :xiexchangeid";

                var p1 = new OracleParameter("tickersymbol", tickerSymbol);
                var p2 = new OracleParameter("xiexchangeid", xiExchangeID);
                object[] tickexparms = { p1, p2 };

                var results = context.Database.SqlQuery<StockExchange.PeerGroupTicker>(sql, tickexparms);

                int newPeerGroupTickerID = results.Any() ? results.First().PeerGroupTickerID : 0;

                if (newPeerGroupTickerID == 0 && !string.IsNullOrEmpty(originalExchangeID))
                {
                    sql = @"select peergrouptickerid, tickersymbol
                              from ems_peer_group_tickers
                             where tickersymbol = :tickersymbol
                               and xiexchangeid is null";

                    object[] tickparms = { p1 };

                    results = context.Database.SqlQuery<StockExchange.PeerGroupTicker>(sql, tickexparms);

                    newPeerGroupTickerID = results.Any() ? results.First().PeerGroupTickerID : 0;
                }

                if (newPeerGroupTickerID == 0)
                {
                    if (!string.IsNullOrEmpty(xiExchangeID))
                    {
                        object[] parameters =
                        {
                            new OracleParameter("tickersymbol", OracleDbType.Varchar2).Value = tickerSymbol,
                            new OracleParameter("xiexchangeid", OracleDbType.Varchar2).Value = xiExchangeID,
                            new OracleParameter("tickerName", OracleDbType.Varchar2).Value = securityName,
                            new OracleParameter("peergrouptickerid", OracleDbType.Decimal).Value = peerGroupTickerID
                        };

                        sql = @"update ems_peer_group_tickers
                               set tickersymbol = :tickersymbol,
                                   xiexchangeid = :xiexchangeid,
                                   TickerName = :tickerName
                             where peergrouptickerid = :peergrouptickerid";

                        context.Database.ExecuteSqlCommand(sql, parameters);
                    }
                }
                else
                {
                    object[] parameters =
                    {
                        new OracleParameter("peergrouptickerid", OracleDbType.Decimal).Value = newPeerGroupTickerID,
                        new OracleParameter("currpeergrouptickerid", OracleDbType.Decimal).Value = peerGroupTickerID
                    };

                    sql = @"update EMS_PEER_GROUP_PROFILE
                               set peergrouptickerid = :peergrouptickerid
                             where peergrouptickerid = :currpeergrouptickerid";

                    context.Database.ExecuteSqlCommand(sql, parameters);

                    sql = @"update EMS_PEER_GRP_CALC_TICKERS
                               set peergrouptickerid = :peergrouptickerid
                             where peergrouptickerid = :currpeergrouptickerid";

                    context.Database.ExecuteSqlCommand(sql, parameters);
                }
            }
        }

        [Trace]
        public void FormatTickerAndExchange(ref string tickerSymbol, ref string xiExchangeID, string marketName)
        {
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();
                var cmd = new OracleCommand(@"begin pkg_ems_peer_group_volatility.formattickerandexchange(intickersymbol => :intickersymbol,
                                                                                                          inxiexchangeid => :inxiexchangeid,
                                                                                                          inmarketname => :inmarketname,
                                                                                                          outtickersymbol => :outtickersymbol,
                                                                                                          outxiexchangeid => :outxiexchangeid); end;", conn);
                cmd.CommandType = CommandType.Text;
                cmd.BindByName = true;

                var inTickerSymbol = new OracleParameter("InTickerSymbol", OracleDbType.Varchar2, tickerSymbol.Length);
                var inXIExchangeID = new OracleParameter("InXIExchangeID", OracleDbType.Varchar2, xiExchangeID.Length);
                var inMarketName = new OracleParameter("InMarketName", OracleDbType.Varchar2, 100);
                var outTicker = new OracleParameter("OutTickerSymbol", OracleDbType.Varchar2, 25);
                var outExchgID = new OracleParameter("OutXIExchangeID", OracleDbType.Varchar2, 25);

                inTickerSymbol.Value = tickerSymbol;
                inXIExchangeID.Value = xiExchangeID;
                inMarketName.Value = marketName;

                outTicker.Direction = ParameterDirection.Output;
                outExchgID.Direction = ParameterDirection.Output;

                cmd.Parameters.Add(inTickerSymbol);
                cmd.Parameters.Add(inXIExchangeID);
                cmd.Parameters.Add(inMarketName);
                cmd.Parameters.Add(outTicker);
                cmd.Parameters.Add(outExchgID);

                cmd.ExecuteNonQuery();

                if (!((Oracle.ManagedDataAccess.Types.OracleString)outTicker.Value).IsNull &&
                    !DBNull.Value.Equals(outTicker.Value) && !string.IsNullOrEmpty(outTicker.Value.ToString()))
                    tickerSymbol = outTicker.Value.ToString();

                if (!((Oracle.ManagedDataAccess.Types.OracleString)outExchgID.Value).IsNull &&
                    !DBNull.Value.Equals(outExchgID.Value) && !string.IsNullOrEmpty(outExchgID.Value.ToString()))
                    xiExchangeID = outExchgID.Value.ToString();
                conn.Close();
            }
        }

        [Trace]
        public ISaveResult SavePeerGroupProfile(PeerGroupProfile peerGroupProfile, int userId)
        {
            object[] parameters = null;
            parameters = new[]
            {
                new OracleParameter("InCompanyId", OracleDbType.Int32).Value = peerGroupProfile.CompanyId,
                new OracleParameter("InPeerGroupProfileId", OracleDbType.Int32).Value =
                    peerGroupProfile.Id,
                new OracleParameter("InWeightingPercent", OracleDbType.Decimal).Value =
                    peerGroupProfile.PeerGroupCalcTicker.TickerWeightingPercent,
                new OracleParameter("InUserId", OracleDbType.Int32).Value = userId

            };

            var result = new SaveResult();
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_peer_group_volatility.UpdateProfileTicker(" +
                                                   "InCompanyId => :InCompanyId, " +
                                                   "InPeerGroupProfileId => :InPeerGroupProfileId, " +
                                                   "InWeightingPercent => :InWeightingPercent," +
                                                   "InUserID => :InUserId); END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error updating profile. {ExceptionMessage}", ex.Message);
                result.Errors.Add("Error updating profile.");
            }
            return result;
        }

        [Trace]
        public ISaveResult SavePeerGroupCalculation(PeerGroupVolatility peerGroupVolatility, int userId, int sessionId)
        {
            var result = new SaveResult();
            int peerGroupVolatilityId;
            var frequency = new AccountingEnumTranslator().TranslateVolatilityCalculationFrequency(peerGroupVolatility.Frequency);
            var durationYears = (peerGroupVolatility.CalculationEndDate - peerGroupVolatility.CalculationStartDate).TotalDays.ToDecimal() / 365;

            if (peerGroupVolatility.Id == 0)
            {
                peerGroupVolatilityId = context.Database.SqlQuery<long>("SELECT SEQ_PeerGroupVolCalcID.Nextval from dual").FirstOrDefault().ToInt();

                context.EMS_PEER_GROUP_VOL_CALC.Add(new EMS_PEER_GROUP_VOL_CALC()
                {
                    COMPANYID = peerGroupVolatility.CompanyId,
                    BEGINDATE = peerGroupVolatility.CalculationStartDate,
                    ENDDATE = peerGroupVolatility.CalculationEndDate,
                    LOOKBACKPERIOD = durationYears,
                    FREQUENCY = frequency,
                    LASTMODUSERID = userId,
                    LASTMODDATETIME = DateTime.Now,
                    PEERGROUPVOLCALCID = peerGroupVolatilityId
                });

                var profiles = context.EMS_PEER_GROUP_PROFILES.Where(x => x.COMPANYID == peerGroupVolatility.CompanyId);
                foreach (var profile in profiles)
                {
                    context.EMS_PEER_GRP_CALC_TICKERS.Add(new EMS_PEER_GRP_CALC_TICKERS()
                    {
                        PEERGRPCALCTICKERSID = context.Database.SqlQuery<long>("SELECT SEQ_PeerGrpCalcTickersID.Nextval from dual").FirstOrDefault().ToInt(),
                        PEERGROUPVOLCALCID = peerGroupVolatilityId,
                        PEERGROUPTICKERID = profile.PEERGROUPTICKERID,
                        TICKERWEIGHTINGPERCENT = profile.TICKERWEIGHTINGPERCENT,
                        PERIODVOLATILITY = 0,
                        LASTMODDATETIME = DateTime.Now,
                        LASTMODUSERID = userId
                    });
                }

                try
                {
                    result.CreatedIds.Add(peerGroupVolatilityId);
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating calculation.");
                    result.AddError("Error creating calculation.");
                    return result;
                }
            }
            else
            {
                peerGroupVolatilityId = peerGroupVolatility.Id;
                var existingEntity = context.EMS_PEER_GROUP_VOL_CALC
                    .FirstOrDefault(x => x.COMPANYID == peerGroupVolatility.CompanyId && x.PEERGROUPVOLCALCID == peerGroupVolatility.Id);

                if (existingEntity == null)
                {
                    Log.Error("Cannot find Peer Group Volatility record.");
                    result.AddError("Cannot find Peer Group Volatility record.");
                    return result;
                }

                existingEntity.CALCULATIONASOFDATE = peerGroupVolatility.CalculationEndDate;
                existingEntity.LOOKBACKPERIOD = durationYears;
                existingEntity.FREQUENCY = frequency;
                existingEntity.BEGINDATE = peerGroupVolatility.CalculationStartDate;
                existingEntity.ENDDATE = peerGroupVolatility.CalculationEndDate;
                existingEntity.LASTMODDATETIME = DateTime.Now;
                existingEntity.LASTMODUSERID = userId;

                try
                {
                    result.RecordsChanged += context.SaveChanges();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error creating calculation.");
                    result.AddError("Error creating calculation.");
                    return result;
                }
            }


            var entity = context.EMS_PEER_GROUP_VOL_CALC.Where(x => x.PEERGROUPVOLCALCID == peerGroupVolatilityId)
                .Select(x => new
                {
                    peerGroupVolCalcId = x.PEERGROUPVOLCALCID,
                    beginDate = x.BEGINDATE,
                    endDate = x.ENDDATE,
                    frequency = x.FREQUENCY
                }).FirstOrDefault();

            if (entity != null)
            {
                // delete ticker prices for date range
                // WI#41115 Removed deletes because of changes. Commented out for now may want to remove in future. 
                // DeleteTickerPrices(entity.peerGroupVolCalcId, peerGroupVolatility.CompanyId);

                // load ticker prices
                var warningMessages = LoadTickerPrices(entity.beginDate, entity.endDate, peerGroupVolatility.CompanyId, sessionId, peerGroupVolatilityId);

                //log warning messages if any
                if (warningMessages.Any())
                {
                    warningMessages.ForEach(message =>
                    {
                        Log.Warning("Ticker prices loaded with warnings: {WarningMessage}", message);
                        result.Warnings.Add(message);
                    });
                }
            }

            var parameters = new[]
            {
                new OracleParameter("InCompanyId", OracleDbType.Int32).Value = peerGroupVolatility.CompanyId,
                new OracleParameter("InPeerGroupVolCalcID", OracleDbType.Int32).Value = peerGroupVolatilityId,
                new OracleParameter("InUserId", OracleDbType.Int32).Value = userId
            };
            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_peer_group_volatility.CalculateVolatility(" +
                                                   "InCompanyId => :InCompanyId," +
                                                   "InPeerGroupVolCalcID => :InPeerGroupVolCalcID," +
                                                   "InUserId => :InUserId);" +
                                                   "END;", parameters);

            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error creating calculation.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error creating calculation.");
                return result;
            }
            return result;
        }

        [Trace]
        public ISaveResult DeletePeerGroupCalculation(int peerGroupVolCalcId, int companyId)
        {
            var result = new SaveResult();
            var entity =
                context.EMS_PEER_GROUP_VOL_CALC.FirstOrDefault(x => x.PEERGROUPVOLCALCID == peerGroupVolCalcId && x.COMPANYID == companyId);
            try
            {
                context.EMS_PEER_GROUP_VOL_CALC.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Database error while deleting the calculation: {ExceptionMessage}", ex.Message);
                result.Errors.Add("Database error while deleting the calculation");
                throw;
            }
            return result;
        }

        [Trace]
        private void DeleteTickerPrices(decimal peerGroupVolCalcId, int companyId)
        {
            var calcTickers = context.EMS_PEER_GRP_CALC_TICKERS.Where(
                x => x.PEERGROUPVOLCALCID == peerGroupVolCalcId)
                .Select(x => new { peerGroupTickerID = x.PEERGROUPTICKERID }).ToList();

            foreach (var ticker in calcTickers)
            {
                try
                {
                    using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
                    {
                        conn.Open();

                        var CommandText = @"delete from ems_peer_group_ticker_prices
                                         where peergrouptickerid = :peergrouptickerid
                                           and pricedate >= (select begindate from EMS_PEER_GROUP_VOL_CALC where peergroupvolcalcid = :peergroupvolcalcid)
                                           and pricedate <= (select enddate from EMS_PEER_GROUP_VOL_CALC where peergroupvolcalcid = :peergroupvolcalcid)";

                        var command = new OracleCommand(CommandText, conn);
                        var pgtid = new OracleParameter("peergrouptickerid", OracleDbType.Int32);
                        var pgvcid = new OracleParameter("peergroupvolcalcid", OracleDbType.Int32);
                        pgtid.Value = (int)ticker.peerGroupTickerID;
                        pgvcid.Value = (int)peerGroupVolCalcId;
                        command.Parameters.Add(pgtid);
                        command.Parameters.Add(pgvcid);
                        command.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Error deleting peer group calc ticker prices.");
                }
            }
        }

        [Trace]
        private List<string> LoadTickerPrices(DateTime beginDate, DateTime endDate, int companyId, int sessionId, int peerGroupVolatilityId)
        {
            var xigniteNoServiceErrorMessage = "XIgnite global historical service is not available.";

            var companyProfileTickers = context.EMS_PEER_GROUP_PROFILES.Where(a => a.COMPANYID == companyId).Select(a =>
                new
                {
                    tickerSymbol = a.EMS_PEER_GROUP_TICKERS.TICKERSYMBOL,
                    xiExchangeID = a.EMS_PEER_GROUP_TICKERS.XIEXCHANGEID
                }).ToList();

            var warningMessages = new List<string>();

            foreach (var ticker in companyProfileTickers)
            {
                var prices = "";
                var priceDates = "";
                var combinedTickerSymbol = _xignite.Combine(ticker.tickerSymbol, ticker.xiExchangeID);

                var quotes = _xignite.GetPricesForTickerUsingV3(combinedTickerSymbol, beginDate, endDate);

                if (quotes == null)
                {
                    if (!warningMessages.Contains(xigniteNoServiceErrorMessage)) warningMessages.Add(xigniteNoServiceErrorMessage);
                }
                else if (quotes.Outcome != XigniteOutcome.Success || quotes.HistoricalQuotes == null)
                {
                    warningMessages.Add($"{ticker.tickerSymbol} - {quotes.Message}");
                }
                else
                {
                    foreach (var quote in quotes.HistoricalQuotes)
                    {
                        priceDates += quote.Date?.ToString("MM/dd/yyyy") + "|";
                        prices += quote.Close + "|";
                    }
                }

                try
                {
                    UpdateTickerPricesFromTempTable(combinedTickerSymbol, sessionId, priceDates, prices, peerGroupVolatilityId);
                }
                catch (Exception ex)
                {
                    if (ex.Message.ToLower().Contains("no data found"))
                    {
                        warningMessages.Add($"No prices for ticker symbol {combinedTickerSymbol} found for the dates between {beginDate.ToShortDateString()} and {endDate.ToShortDateString()}");
                    }
                }
            }
            return warningMessages;
        }

        [Trace]
        private void UpdateTickerPricesFromTempTable(string tickerSymbol, int sessionId, string priceDates, string prices, int peerGroupVolatilityId)
        {
            using (var conn = new OracleConnection(context.Database.Connection.ConnectionString))
            {
                conn.Open();

                var CommandText = "DELETE FROM ems_temp_peer_grp_prices WHERE sessionid = :sessionId";
                var command = new OracleCommand(CommandText, conn);
                var sessionParam = new OracleParameter("sessionId", sessionId);
                command.Parameters.Add(sessionParam);
                command.ExecuteNonQuery();

                var tickerSymbolParam = new OracleParameter("tickerSymbol", tickerSymbol);
                var priceDatesParam = new OracleParameter("priceDates", priceDates);
                var pricesParam = new OracleParameter("prices", prices);
                var peerGroupVolatilityParam = new OracleParameter("peerGroupVolatilityId", peerGroupVolatilityId);
                command.Parameters.Add(tickerSymbolParam);
                command.Parameters.Add(priceDatesParam);
                command.Parameters.Add(pricesParam);
                command.Parameters.Add(peerGroupVolatilityParam);

                command.CommandText = "INSERT INTO ems_temp_peer_grp_prices VALUES(:sessionId, :tickerSymbol, :priceDates, :prices, :peerGroupVolatilityId)";
                command.ExecuteNonQuery();

                var sessionIdParam = new OracleParameter("InSessionId", sessionId);
                var parameters = new object[] { sessionIdParam };
                context.Database.ExecuteSqlCommand(
                    "BEGIN pkg_ems_peer_group_volatility.UpdateTickersFromTmpTbl(InSessionId => :InSessionId); END;",
                    parameters);
                conn.Close();
            }
        }

        [Trace]
        private List<PeerGroupVolatility> QueryPeerGroupVolatilities(int companyId, int? peerGroupVolatilityId)
        {
            var peerGroupVoalatilityList = new List<PeerGroupVolatility>();
            var predicate = PredicateBuilder.True<EMS_PEER_GROUP_VOL_CALC>();
            var translator = new AccountingEnumTranslator();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (peerGroupVolatilityId.HasValue)
            {
                predicate = predicate.And(x => x.PEERGROUPVOLCALCID == peerGroupVolatilityId.Value);
            }

            var enities = context.EMS_PEER_GROUP_VOL_CALC.AsExpandable().Where(predicate).Select(x => new
            {
                PeerGroupVolatilityId = x.PEERGROUPVOLCALCID,
                CalculationStartDate = x.BEGINDATE,
                CalculationEndDate = x.ENDDATE,
                DurationYears = x.LOOKBACKPERIOD,
                VolatilityCalculationFrequency = x.FREQUENCY,
                PeerGroupCalcTickers = x.EMS_PEER_GRP_CALC_TICKERS
            }).OrderByDescending(x => x.CalculationEndDate);

            var materializedEntities = enities.ToList();

            materializedEntities.ForEach(entity =>
            {
                var peerGroupVolatility = new PeerGroupVolatility
                {
                    Id = entity.PeerGroupVolatilityId.ToInt(),
                    CalculationStartDate = entity.CalculationStartDate.Date,
                    CalculationEndDate = entity.CalculationEndDate.Date,
                    DurationYears = entity.DurationYears,
                    Frequency = translator.TranslateVolatilityCalculationFrequency(entity.VolatilityCalculationFrequency),
                };

                var calcTickersEntites = entity.PeerGroupCalcTickers.ToList();

                if (peerGroupVolatilityId.HasValue)
                {
                    var peerGroupCalcTickers = new List<PeerGroupCalcTicker>();
                    calcTickersEntites.ForEach(peerGroupCalcTicker =>
                    {
                        var ticker = new PeerGroupCalcTicker
                        {
                            TickerSymbol = peerGroupCalcTicker.EMS_PEER_GROUP_TICKERS.TICKERSYMBOL,
                            TickerName = peerGroupCalcTicker.EMS_PEER_GROUP_TICKERS.TICKERNAME,
                            PeriodVolatility = peerGroupCalcTicker.PERIODVOLATILITY,
                            TickerWeightingPercent = peerGroupCalcTicker.TICKERWEIGHTINGPERCENT,
                            PriceDate = context.EMS_PEER_GROUP_TICKER_PRICES
                                .Where(x => x.PEERGROUPTICKERID == peerGroupCalcTicker.PEERGROUPTICKERID &&
                                            x.PRICEDATE >= entity.CalculationStartDate)
                                .Min(x => (DateTime?)x.PRICEDATE)
                        };
                        peerGroupCalcTickers.Add(ticker);
                    });
                    peerGroupVolatility.PeerGroupTickers = peerGroupCalcTickers;
                }
                peerGroupVolatility.WeightedAverageVolatility = calcTickersEntites.Sum(a => Math.Round(a.PERIODVOLATILITY * a.TICKERWEIGHTINGPERCENT / 100, 6));
                peerGroupVoalatilityList.Add(peerGroupVolatility);
            });
            return peerGroupVoalatilityList;
        }

        [Trace]
        public List<PeerGroupTickerPrice> GetPeerGroupTickerPrices(int peerGroupVolatilityCalculationId)
        {
            var prices = new List<PeerGroupTickerPrice>();

            var entities =
                context.EMS_PEER_GROUP_VOL_CALC.Where(x => x.PEERGROUPVOLCALCID == peerGroupVolatilityCalculationId)
                    .Select(x => new
                    {
                        tickers = x.EMS_PEER_GRP_CALC_TICKERS,
                        beginDate = x.BEGINDATE,
                        endDate = x.ENDDATE
                    });

            foreach (var entity in entities)
            {
                foreach (var ticker in entity.tickers.OrderBy(x => x.EMS_PEER_GROUP_TICKERS.TICKERSYMBOL))
                {
                    var pricesForTicker = ticker.EMS_PEER_GROUP_TICKERS.EMS_PEER_GROUP_TICKER_PRICES.Where(x => x.PEERGROUPVOLCALCID == peerGroupVolatilityCalculationId && x.PEERGROUPVOLCALCID != null);

                    // New records should have a Peergroup id but old records will not be fixed. WI# 41115
                    if (!pricesForTicker.Any())
                    {
                        pricesForTicker = ticker.EMS_PEER_GROUP_TICKERS.EMS_PEER_GROUP_TICKER_PRICES.Where(x =>
                            x.PRICEDATE >= entity.beginDate && x.PRICEDATE <= entity.endDate && x.PEERGROUPVOLCALCID == null);
                    }

                    var results = pricesForTicker.Select(x => new
                    {
                        price = x.PRICE,
                        date = x.PRICEDATE,
                        symbol = x.EMS_PEER_GROUP_TICKERS.TICKERSYMBOL,
                        name = x.EMS_PEER_GROUP_TICKERS.TICKERNAME,
                        peerGroupVCalcID = x.PEERGROUPVOLCALCID
                    }).OrderBy(x => x.price);

                    foreach (var price in results)
                    {

                        var tickerPrice = new PeerGroupTickerPrice();
                        tickerPrice.TickerSymbol = price.symbol;
                        tickerPrice.TickerName = "\"" + price.name + "\"";
                        tickerPrice.TickerPrice = price.price;
                        tickerPrice.PriceDate = price.date;
                        prices.Add(tickerPrice);
                    }
                }
            }
            return prices.OrderBy(x => x.TickerSymbol).ThenBy(x => x.PriceDate).ToList();
        }

        [Trace]
        public List<StockExchange.TickerExchange> GetTickerExchanges(string TickerSymbol, string SecurityName, string MarketName)
        {
            var result = new List<StockExchange.TickerExchange>();

            if (TickerSymbol != null && SecurityName != null && MarketName != null)
            {
                var sql = @"select tickersymbol, securityname, xiexchangeid, exchangename, usaexchangeflag
                          from (select xt.tickersymbol, xt.securityname, xt.xiexchangeid, x.name exchangename, x.usaexchangeflag, x.sortorder
                                  From ems_stock_exchange_tickers xt, ems_stock_exchange x
                                 where tickersymbol = :TickerSymbol
                                   and x.xiexchangeid = xt.xiexchangeid
                                 union
                                select t.tickersymbol, t.securityname, m.xiexchangeid, x.name exchangename, 'Y' usaexchangeflag, x.sortorder
                                  from ems_stock_exchange_market_map m, ems_stock_exchange x,
                                       (select :TickerSymbol tickersymbol, :SecurityName securityname, :MarketName marketname from dual) t
                                 where m.marketname = t.marketname
                                   and x.xiexchangeid = m.xiexchangeid
                                 order by sortorder)";
                object[] tickexparms =
                {
                    new OracleParameter("TickerSymbol", OracleDbType.Varchar2).Value = TickerSymbol,
                    new OracleParameter("TickerSymbol", OracleDbType.Varchar2).Value = TickerSymbol,
                    new OracleParameter("SecurityName", OracleDbType.Varchar2).Value = SecurityName,
                    new OracleParameter("Marketname", OracleDbType.Varchar2).Value = MarketName
                };

                result = context.Database.SqlQuery<StockExchange.TickerExchange>(sql, tickexparms).ToList();
            }
            else
            {
                var sql = @"select tickersymbol, securityname, xiexchangeid, exchangename, usaexchangeflag
                          from (select xt.tickersymbol, xt.securityname, xt.xiexchangeid, x.name exchangename, x.usaexchangeflag, x.sortorder
                                  From ems_stock_exchange_tickers xt, ems_stock_exchange x
                                 where tickersymbol = :TickerSymbol
                                   and x.xiexchangeid = xt.xiexchangeid
                                 order by sortorder)";
                object[] tickexparms =
                {
                    new OracleParameter("TickerSymbol", OracleDbType.Varchar2).Value = TickerSymbol
                };

                result = context.Database.SqlQuery<StockExchange.TickerExchange>(sql, tickexparms).ToList();
            }

            return result;
        }

        #endregion

        #region Analytics Performance Factor
        [Trace]
        public ISaveResult SaveAnalyticsPerformanceFactor(AnalyticsPerformanceFactor performanceFactor)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            var awardType = awardTypeTranslator.TranslateAwardType(performanceFactor.AwardType, "");
            if (!string.IsNullOrEmpty(performanceFactor.AwardNumber))
            {
                int awardId;
                // get award Id
                try
                {
                    awardId = GetAwardId(performanceFactor.CompanyId, performanceFactor.AwardNumber, performanceFactor.GrantDate, awardType);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Grant does not exist");
                    result.Errors.Add("Grant does not exist.");
                    return result;
                }

                if (awardId == 0)
                {
                    result.Errors.Add("Grant does not exist.");
                    return result;
                }

                var APFId =
                    context.EMS_ANALYTICS_PERFORMANCE_FACTORS.Where(
                        x =>
                            x.COMPANYID == performanceFactor.CompanyId && x.AWARDTYPE == awardType &&
                            x.GRANTDATE == performanceFactor.GrantDate &&
                            x.AWARDID == awardId).Select(x => x.ANALYTICSPERFORMANCEFACTORID).FirstOrDefault().ToInt();

                if ((performanceFactor.Id == 0 && APFId > 0) ||
                    (APFId > 0 && performanceFactor.Id > 0 &&
                     (APFId != performanceFactor.Id)))
                {
                    result.Errors.Add("Grant already exists");
                    return result;
                }
                int perfTreatmentTypeId;
                string perfTreatmentType;
                if (awardType == "PNQ" || awardType == "N")
                {
                    perfTreatmentTypeId =
                        context.BS__EMS_OPTION_GRANTS.Where(
                            x =>
                                x.COMPANYID == performanceFactor.CompanyId && x.GRANTNUMBER == performanceFactor.AwardNumber &&
                                x.OPTIONTYPECODE == awardType)
                            .Select(x => x.PERFTREATMENTTYPEID)
                            .FirstOrDefault()
                            .ToInt();
                }
                else
                {
                    perfTreatmentTypeId =
                        context.EMS_RS_AWARDS.Where(
                            x => x.COMPANYID == performanceFactor.CompanyId && x.AWARDNUMBER == performanceFactor.AwardNumber)
                            .Select(x => x.PERFTREATMENTTYPEID)
                            .FirstOrDefault().ToInt();
                }

                switch (perfTreatmentTypeId)
                {
                    case 1:
                        perfTreatmentType = "P";
                        break;
                    case 2:
                        perfTreatmentType = "M";
                        break;
                    default:
                        perfTreatmentType = "N";
                        break;
                }

                if (perfTreatmentType == "M")
                {
                    result.Errors.Add("Award Number is market-based award for which APF is not applicable.");
                }
            }

            if (performanceFactor.Id > 0)
            {
                result = PersistAnalyticsPerformanceFactor(performanceFactor, false);
            }
            else
            {
                result = PersistAnalyticsPerformanceFactor(performanceFactor, true);
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteAnalyticsPerformanceFactor(int performanceFactorId)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_ANALYTICS_PERFORMANCE_FACTORS.FirstOrDefault(x => x.ANALYTICSPERFORMANCEFACTORID == performanceFactorId);
                context.EMS_ANALYTICS_PERFORMANCE_FACTORS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error deleting record.");
                Log.Error(ex, "Error deleting error");
            }
            return result;
        }

        [Trace]
        private SaveResult PersistAnalyticsPerformanceFactor(AnalyticsPerformanceFactor performanceFactor, bool createNew)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            EMS_ANALYTICS_PERFORMANCE_FACTOR entity;
            if (createNew)
            {
                entity = new EMS_ANALYTICS_PERFORMANCE_FACTOR();
                var key =
                    context.Database.SqlQuery<long>(
                        "SELECT SEQ_EXPECTEDVESTFACTORID.nextval as AnalyticsPerformanceFactorID from dual")
                        .FirstOrDefault();
                entity.ANALYTICSPERFORMANCEFACTORID = key.ToInt();
                entity.COMPANYID = performanceFactor.CompanyId;
            }
            else
            {
                entity =
                    context.EMS_ANALYTICS_PERFORMANCE_FACTORS.FirstOrDefault(x => x.ANALYTICSPERFORMANCEFACTORID == performanceFactor.Id && x.COMPANYID == performanceFactor.CompanyId);
                if (entity == null)
                {
                    result.Errors.Add("Could not find EVF Performance Factor to update.");
                    return result;
                }
            }
            entity.AWARDTYPE = awardTypeTranslator.TranslateAwardType(performanceFactor.AwardType, "");
            entity.GRANTDATE = performanceFactor.GrantDate;
            entity.AWARDNUMBER = performanceFactor.AwardNumber;
            entity.STOCKOPTIONPLANID = performanceFactor.Plan;
            entity.ANALYTICSPERFORMANCEFACTOR = performanceFactor.AnalyticsPerfFactor;
            entity.AWARDID =
                GetAwardId(performanceFactor.CompanyId, performanceFactor.AwardNumber, performanceFactor.GrantDate,
                    awardTypeTranslator.TranslateAwardType(performanceFactor.AwardType, ""));
            entity.SOURCE_FLAG = "O"; //means it's being set from UI
            entity.CYCLE = (performanceFactor.VestingDate == DateTime.MinValue || performanceFactor.VestingDate == default) ? (DateTime?)null : performanceFactor.VestingDate;
            entity.METRIC = performanceFactor.MetricNumber;
            try
            {
                if (createNew)
                {
                    context.EMS_ANALYTICS_PERFORMANCE_FACTORS.Add(entity);
                }
                result.RecordsChanged = context.SaveChanges();

                if (createNew)
                {
                    foreach (var paMapping in performanceFactor.ParticipantAttributes)
                    {
                        foreach (var paValue in paMapping.ParticipantAttributeValues)
                        {
                            var performancePAMappingDb = new EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                            performancePAMappingDb.ANALYTICSPERFORMANCEFACTORID = entity.ANALYTICSPERFORMANCEFACTORID;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.ParticipantAttributeId;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paValue;
                            context.EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                            context.SaveChanges();
                        }
                    }
                }
                else
                {
                    //delete existing values for a specific participantID and ANALYTICSPERFORMANCEFACTORID types and re-add
                    var paMapped = context.EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Where(x => x.ANALYTICSPERFORMANCEFACTORID == performanceFactor.Id);

                    foreach (var pa in performanceFactor.ParticipantAttributes)
                    {
                        var paMappingsToRemove = paMapped.Where(x => x.EQUITYHOLDERATTRIBUTEID == pa.ParticipantAttributeId);
                        context.EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING.RemoveRange(paMappingsToRemove);
                        context.SaveChangesAsync().GetAwaiter().GetResult();
                    }

                    foreach (var paMapping in performanceFactor.ParticipantAttributes.SelectMany(mapping => mapping.ParticipantAttributeValues.Select(value => new { Mapping = mapping, Value = value })))
                    {
                        var performancePAMappingDb = new EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                        performancePAMappingDb.ANALYTICSPERFORMANCEFACTORID = performanceFactor.Id;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.Mapping.ParticipantAttributeId;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paMapping.Value;
                        context.EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                    }
                }
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error saving EVF Perfromance factor.");
                Log.Error(ex, "Error saving performance factor.");
                return result;
            }
            return result;
        }

        [Trace]
        private List<AnalyticsPerformanceFactor> QueryAnalyticsPerformanceFactors(int companyId, int? AnalyticsPerformanceFactorsId)
        {
            var AnalyticsPerformanceFactors = new List<AnalyticsPerformanceFactor>();
            var predicate = PredicateBuilder.True<EMS_ANALYTICS_PERFORMANCE_FACTOR>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (AnalyticsPerformanceFactorsId.HasValue)
            {
                predicate = predicate.And(x => x.ANALYTICSPERFORMANCEFACTORID == AnalyticsPerformanceFactorsId.Value);
            }
            var awardTypeTranslator = new AwardEnumTranslator();
            var entities = context.EMS_ANALYTICS_PERFORMANCE_FACTORS.AsExpandable().Where(predicate).Select(
                x => new
                {
                    AnalyticsPerformanceFactorId = x.ANALYTICSPERFORMANCEFACTORID,
                    AwardType = x.AWARDTYPE ?? "",
                    GrantDate = x.GRANTDATE,
                    AwardNumber = x.AWARDNUMBER,
                    AnalyticsPerformanceFactor = x.ANALYTICSPERFORMANCEFACTOR,
                    StockIncetivePlanId = x.STOCKOPTIONPLANID,
                    Cycle = x.CYCLE,
                    Metric = x.METRIC,
                    ParticipantAttributes = context.EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING
                        .Where(y => y.ANALYTICSPERFORMANCEFACTORID == x.ANALYTICSPERFORMANCEFACTORID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList()
                }
                );

            foreach (var entity in entities.ToList())
            {
                var planName =
                    context.BS__EMS_STOCK_OPTION_PLANS.Where(x => x.STOCKOPTIONPLANID == entity.StockIncetivePlanId.Value)
                        .Select(x => x.STOCKOPTIONPLANNAME)
                        .FirstOrDefault();
                var AnalyticsPerformanceFactor = new AnalyticsPerformanceFactor();
                AnalyticsPerformanceFactor.Id = entity.AnalyticsPerformanceFactorId.ToInt();
                AnalyticsPerformanceFactor.AwardType = awardTypeTranslator.TranslateAwardType(entity.AwardType);
                AnalyticsPerformanceFactor.GrantDate = entity.GrantDate.ToDateTime();
                AnalyticsPerformanceFactor.AwardNumber = entity.AwardNumber;
                AnalyticsPerformanceFactor.AnalyticsPerfFactor = entity.AnalyticsPerformanceFactor.ToDecimal();
                AnalyticsPerformanceFactor.Plan = entity.StockIncetivePlanId.ToInt();
                AnalyticsPerformanceFactor.PlanName = planName;
                AnalyticsPerformanceFactor.VestingDate = entity.Cycle;
                AnalyticsPerformanceFactor.MetricNumber = entity.Metric;

                var paMapping = new List<EquityHolderAttributeDTO>();
                foreach (var pa in entity.ParticipantAttributes)
                {
                    var paType = new EquityHolderAttributeDTO();
                    paType.ParticipantAttributeId = pa.ParticipantAttributeId.ToInt();
                    paType.ParticipantAttributeName = pa.ParticipantAttributeName;
                    paType.ParticipantAttributeValues = new List<string>();
                    foreach (string value in pa.ParticipantAttributeValues)
                    {
                        paType.ParticipantAttributeValues.Add(value);
                    }
                    paMapping.Add(paType);
                }
                AnalyticsPerformanceFactor.ParticipantAttributes = paMapping;
                AnalyticsPerformanceFactors.Add(AnalyticsPerformanceFactor);
            }

            return AnalyticsPerformanceFactors;
        }

        #endregion

        #region Expected Vest Factor Performance Factor
        // TODO : handle the association for MSSB
        [Trace]
        public ISaveResult SaveEVFPerformanceFactor(EVFPerformanceFactor performanceFactor, int userId=0)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            var awardType = awardTypeTranslator.TranslateAwardType(performanceFactor.AwardType, "");
            if (!string.IsNullOrEmpty(performanceFactor.AwardNumber))
            {
                if (performanceFactor.GrantPackageCodeId > 0)
                {
                    result.AddError(
                        "You cannot attach an EVF value to a single award and a Grant Package Code at the same time" +
                        "If you want to assign the EVF to one award, remove the reference to the Grant Package Code." +
                        "If you want to assign the EVF to all awards with the same Grant Package Code, remove the Award Number to /'Save./'");
                    return result;
                }
                int awardId;
                // get award Id
                try
                {
                    awardId = GetAwardId(performanceFactor.CompanyId, performanceFactor.AwardNumber, performanceFactor.GrantDate, awardType);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Grant does not exist");
                    result.Errors.Add("Grant does not exist.");
                    return result;
                }

                if (awardId == 0)
                {
                    result.Errors.Add("Grant does not exist.");
                    return result;
                }

                var EVFId =
                    context.EMS_EXPECTED_VEST_FACTORS.Where(
                        x =>
                            x.COMPANYID == performanceFactor.CompanyId && x.AWARDTYPE == awardType &&
                            x.ASOFDATE == performanceFactor.AsOfDate && x.GRANTDATE == performanceFactor.GrantDate &&
                            x.AWARDID == awardId).Select(x => x.EXPECTEDVESTFACTORID).FirstOrDefault().ToInt();

                if ((performanceFactor.Id == 0 && EVFId > 0) ||
                    (EVFId > 0 && performanceFactor.Id > 0 &&
                     (EVFId != performanceFactor.Id)))
                {
                    result.Errors.Add("Grant already exists");
                    return result;
                }
                int perfTreatmentTypeId;
                string perfTreatmentType;
                if (awardType == "PNQ" || awardType == "N")
                {
                    perfTreatmentTypeId =
                        context.BS__EMS_OPTION_GRANTS.Where(
                            x =>
                                x.COMPANYID == performanceFactor.CompanyId && x.GRANTNUMBER == performanceFactor.AwardNumber &&
                                x.OPTIONTYPECODE == awardType)
                            .Select(x => x.PERFTREATMENTTYPEID)
                            .FirstOrDefault()
                            .ToInt();
                }
                else
                {
                    perfTreatmentTypeId =
                        context.EMS_RS_AWARDS.Where(
                            x => x.COMPANYID == performanceFactor.CompanyId && x.AWARDNUMBER == performanceFactor.AwardNumber)
                            .Select(x => x.PERFTREATMENTTYPEID)
                            .FirstOrDefault().ToInt();
                }

                switch (perfTreatmentTypeId)
                {
                    case 1:
                        perfTreatmentType = "P";
                        break;
                    case 2:
                        perfTreatmentType = "M";
                        break;
                    default:
                        perfTreatmentType = "N";
                        break;
                }

                if (perfTreatmentType == "M")
                {
                    result.Errors.Add("Award Number is market-based award for which EVF is not applicable.");
                }
            }
            else if (performanceFactor.GrantPackageCodeId > 0)
            {
                var EVFId =
                    context.EMS_EXPECTED_VEST_FACTORS.Where(
                        x =>
                            x.COMPANYID == performanceFactor.CompanyId && x.ASOFDATE == performanceFactor.GrantDate &&
                            x.ASOFDATE == performanceFactor.AsOfDate &&
                            x.AWARDTYPE == awardType &&
                            x.GRANTPACKAGECODEID == performanceFactor.GrantPackageCodeId
                            ).Select(x => x.EXPECTEDVESTFACTORID).FirstOrDefault().ToInt();
                if (EVFId > 0 && performanceFactor.Id == 0)
                {
                    result.Errors.Add("Duplicate Entry");
                    return result;
                }
            }
            if (performanceFactor.Id > 0)
            {
                result = PersistEVFPerformanceFactor(performanceFactor, false,userId);
            }
            else
            {
                result = PersistEVFPerformanceFactor(performanceFactor, true, userId);
            }

            return result;
        }

        [Trace]
        private int GetAwardId(int companyId, string awardNumber, DateTime awardDate, string awardType)
        {
            int awardId;
            if (awardType == "PNQ" || awardType == "N")
            {
                awardId =
                    context.BS__EMS_OPTION_GRANTS.Where(
                        x =>
                            x.COMPANYID == companyId &&
                            x.GRANTNUMBER == awardNumber &&
                            x.GRANTDATE == awardDate &&
                            x.OPTIONTYPECODE == awardType).Select(x => x.GRANTID).FirstOrDefault().ToInt();
            }
            else
            {
                awardId =
                    context.EMS_RS_AWARDS.Where(
                        x => x.COMPANYID == companyId && x.AWARDDATE == awardDate && x.AWARDNUMBER == awardNumber)
                        .Select(x => x.RSAWARDID)
                        .FirstOrDefault()
                        .ToInt();
            }
            return awardId;
        }

        [Trace]
        public ISaveResult DeleteEVFPerformanceFactor(int performanceFactorId)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_EXPECTED_VEST_FACTORS.FirstOrDefault(x => x.EXPECTEDVESTFACTORID == performanceFactorId);
                context.EMS_EXPECTED_VEST_FACTORS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error deleting record.");
                Log.Error(ex, "Error deleting record");
            }
            return result;
        }

        [Trace]
        private SaveResult PersistEVFPerformanceFactor(EVFPerformanceFactor performanceFactor, bool createNew, int userId = 0)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            EMS_EXPECTED_VEST_FACTOR entity;
            if (createNew)
            {
                entity = new EMS_EXPECTED_VEST_FACTOR();
                var key =
                    context.Database.SqlQuery<long>(
                        "SELECT SEQ_EXPECTEDVESTFACTORID.nextval as ExpectedVestFactorID from dual")
                        .FirstOrDefault();
                entity.EXPECTEDVESTFACTORID = key.ToInt();
                entity.COMPANYID = performanceFactor.CompanyId;
            }
            else
            {
                entity =
                    context.EMS_EXPECTED_VEST_FACTORS.FirstOrDefault(x => x.EXPECTEDVESTFACTORID == performanceFactor.Id && x.COMPANYID == performanceFactor.CompanyId);
                if (entity == null)
                {
                    result.Errors.Add("Could not find EVF Performance Factor to update.");
                    return result;
                }
            }
            entity.AWARDTYPE = performanceFactor.AwardType.ToString();
            entity.ASOFDATE = performanceFactor.AsOfDate;
            entity.GRANTDATE = performanceFactor.GrantDate;
            entity.AWARDNUMBER = performanceFactor.AwardNumber;
            entity.STOCKOPTIONPLANID = performanceFactor.Plan;
            entity.GRANTPACKAGECODEID = performanceFactor.GrantPackageCodeId;
            entity.EXPECTEDVESTFACTOR = performanceFactor.ExpectedVestFactor;
            entity.AWARDID =
                GetAwardId(performanceFactor.CompanyId, performanceFactor.AwardNumber, performanceFactor.GrantDate,
                    awardTypeTranslator.TranslateAwardType(performanceFactor.AwardType, ""));
            entity.SOURCE_FLAG = "O"; //means it's being set from UI
            entity.VESTDATE = (performanceFactor.VestingDate == DateTime.MinValue || performanceFactor.VestingDate == default) ? (DateTime?)null : performanceFactor.VestingDate;
            entity.METRIC = performanceFactor.MetricId;
            entity.PERFSCHEDULEID = performanceFactor.PerfCycle;
            entity.LASTMODUSERID = userId;
            entity.LASTMODDATETIME = DateTime.Now;
            try
            {
                if (createNew)
                {
                    context.EMS_EXPECTED_VEST_FACTORS.Add(entity);
                }
                result.RecordsChanged = context.SaveChanges();

                if (createNew)
                {
                    foreach (var paMapping in performanceFactor.ParticipantAttributes)
                    {
                        foreach (var paValue in paMapping.ParticipantAttributeValues)
                        {
                            var performancePAMappingDb = new EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                            performancePAMappingDb.EXPECTEDVESTFACTORID = entity.EXPECTEDVESTFACTORID;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.ParticipantAttributeId;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paValue;
                            context.EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                            context.SaveChanges();
                        }
                    }
                }
                else
                {
                    //delete existing values for a specific participantID and EXPECTEDVESTFACTORID types and re-add
                    var paMapped = context.EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Where(x => x.EXPECTEDVESTFACTORID == performanceFactor.Id);

                    foreach (var pa in performanceFactor.ParticipantAttributes)
                    {
                        var paMappingsToRemove = paMapped.Where(x => x.EQUITYHOLDERATTRIBUTEID == pa.ParticipantAttributeId);
                        context.EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING.RemoveRange(paMappingsToRemove);
                        context.SaveChangesAsync().GetAwaiter().GetResult();
                    }

                    foreach (var paMapping in performanceFactor.ParticipantAttributes.SelectMany(mapping => mapping.ParticipantAttributeValues.Select(value => new { Mapping = mapping, Value = value })))
                    {
                        var performancePAMappingDb = new EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                        performancePAMappingDb.EXPECTEDVESTFACTORID = performanceFactor.Id;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.Mapping.ParticipantAttributeId;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paMapping.Value;
                        context.EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                    }
                }
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error saving EVF Perfromance factor.");
                Log.Error(ex, "Error saving performance factor.");
                return result;
            }
            return result;
        }

        [Trace]
        public (decimal? min, decimal? max) GetMinMaxPerformanceFactors(string awardNumber, int companyId, DateTime grantDate, AwardType awardType, decimal? metricNumber, decimal? perfScheduleId)
        {
            var awardTypeTranslator = new AwardEnumTranslator();
            decimal? min = null;
            decimal? max = null;
            decimal? awardId = GetAwardId(companyId, awardNumber, grantDate,
                    awardTypeTranslator.TranslateAwardType(awardType, ""));

            if (awardId != 0)
            {
                var query = context.EMS_RS_AWARD_BANKING
                    .Where(banking => banking.RSAWARDID == awardId || banking.GRANTID == awardId)
                    .Join(context.EMS_PERF_SEGMENT_METRICS,
                        banking => banking.SEGMENTMETRICID,
                        metric => metric.SEGMENTMETRICID,
                        (banking, metric) => new
                        {
                            banking,
                            metric
                        })
                    .GroupBy(x => x.metric.UNIQUEMETRICID == metricNumber)
                    .Select(g => new
                    {
                        IsTargetMetric = g.Key,
                        MinValue = g.Key ? g.Select(x => x.banking.MINPERFFACTOR).FirstOrDefault()
                                         : g.Max(x => x.banking.MINPERFFACTOR),
                        MaxValue = g.Key ? g.Select(x => x.banking.MAXPERFFACTOR).FirstOrDefault()
                                         : g.Min(x => x.banking.MAXPERFFACTOR)
                    })
                    .OrderByDescending(x => x.IsTargetMetric)
                    .FirstOrDefault();

                min = query?.MinValue;
                max = query?.MaxValue;
            }
            else
            {
                var metricData = context.EMS_PERF_SEGMENT_METRICS
                    .Where(m => m.UNIQUEMETRICID == metricNumber && m.PERFSCHEDULEID == perfScheduleId)
                    .Select(m => new { m.MINPERFFACTOR, m.MAXPERFFACTOR })
                    .FirstOrDefault();

                min = metricData?.MINPERFFACTOR;
                max = metricData?.MAXPERFFACTOR;
            }

            return (min, max);
        }

        [Trace]
        private List<EVFPerformanceFactor> QueryEVFPerformanceFactors(int companyId, int? EVFPerformanceFactorsId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false)
        {
            var EVFPerformanceFactors = new List<EVFPerformanceFactor>();
            var predicate = PredicateBuilder.True<EMS_EXPECTED_VEST_FACTOR>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildEVFPerformanceFactorsListFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }
            var sortCol = ParseEVFPerformanceFactorsSortColumn(sortColumn);
            if (EVFPerformanceFactorsId.HasValue)
            {
                predicate = predicate.And(x => x.EXPECTEDVESTFACTORID == EVFPerformanceFactorsId.Value);
            }
            var awardTypeTranslator = new AwardEnumTranslator();
            var entities = context.EMS_EXPECTED_VEST_FACTORS.AsExpandable().Where(predicate).Select(
                x => new
                {
                    ExpectedPerformanceFactorId = x.EXPECTEDVESTFACTORID,
                    AwardType = x.AWARDTYPE ?? "",
                    GrantDate = x.GRANTDATE,
                    ASOfDate = x.ASOFDATE,
                    AwardNumber = x.AWARDNUMBER,
                    ExpectedVestFactor = x.EXPECTEDVESTFACTOR,
                    StockIncetivePlanId = x.STOCKOPTIONPLANID,
                    PlanName = context.BS__EMS_STOCK_OPTION_PLANS.Where(p => p.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID.Value)
                        .Select(p => p.STOCKOPTIONPLANNAME)
                        .FirstOrDefault(),
                    GrantPackageCodeId = x.GRANTPACKAGECODEID,
                    GrantPackageCode = context.BS__LOOKUP_VALUES.Where(gc => gc.LOOKUPID == x.GRANTPACKAGECODEID.Value && gc.COMPANYID == companyId)
                        .Select(gc => gc.VALUE)
                        .FirstOrDefault(),
                    VestDate = x.VESTDATE,
                    Metric = x.METRIC,
                    PerfCycle = x.PERFSCHEDULEID,
                    PerfCycleName = context.EMS_PERF_SCHEDULES.Where(sc => sc.PERFSCHEDULEID == x.PERFSCHEDULEID).FirstOrDefault().SCHEDULENAME,
                    MetricSortDetails = context.EMS_PERF_SEGMENT_METRICS.Where(m => m.UNIQUEMETRICID == x.METRIC && x.PERFSCHEDULEID == m.PERFSCHEDULEID).Select(m => new { MetricName = m.METRICNAME, MetricNumber = m.UNIQUEMETRICID }).FirstOrDefault(),
                    MetricName = context.EMS_PERF_SEGMENT_METRICS.Where(m => m.UNIQUEMETRICID == x.METRIC && x.PERFSCHEDULEID == m.PERFSCHEDULEID).Select(m => m.UNIQUEMETRICID + "-" + m.METRICNAME).FirstOrDefault(),
                    ParticipantAttributes = context.EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING
                        .Where(y => y.EXPECTEDVESTFACTORID == x.EXPECTEDVESTFACTORID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList()
                }
            );

            if (sortCol == "MetricSortDetails")
            {
                entities = sortDescending
                    ? entities.OrderByDescending(x => x.MetricSortDetails.MetricNumber).ThenByDescending(x => x.MetricSortDetails.MetricName)
                    : entities.OrderBy(x => x.MetricSortDetails.MetricNumber).ThenBy(x => x.MetricSortDetails.MetricName);
            }
            else
            {
                entities = entities.Sort(sortCol, sortDescending);
            }

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materializedEntities)
            {
                var EVFPerformanceFactor = new EVFPerformanceFactor();
                EVFPerformanceFactor.Id = entity.ExpectedPerformanceFactorId.ToInt();
                EVFPerformanceFactor.AwardType = awardTypeTranslator.TranslateAwardType(entity.AwardType);
                EVFPerformanceFactor.GrantDate = entity.GrantDate.ToDateTime();
                EVFPerformanceFactor.AsOfDate = entity.ASOfDate.ToDateTime();
                EVFPerformanceFactor.AwardNumber = entity.AwardNumber;
                EVFPerformanceFactor.ExpectedVestFactor = entity.ExpectedVestFactor.ToDecimal();
                EVFPerformanceFactor.Plan = entity.StockIncetivePlanId.ToInt();
                EVFPerformanceFactor.PlanName = entity.PlanName;
                EVFPerformanceFactor.GrantPackageCodeId = entity.GrantPackageCodeId.ToInt();
                EVFPerformanceFactor.GrantPackageCode = entity.GrantPackageCode;
                EVFPerformanceFactor.VestingDate = entity.VestDate;
                EVFPerformanceFactor.MetricNumber = entity.Metric;
                EVFPerformanceFactor.MetricId = entity.Metric;
                EVFPerformanceFactor.PerfCycle = entity.PerfCycle;
                EVFPerformanceFactor.PerfCycleName = entity.PerfCycleName;
                EVFPerformanceFactor.MetricName = entity.MetricName;

                var paMapping = new List<EquityHolderAttributeDTO>();
                foreach (var pa in entity.ParticipantAttributes)
                {
                    var paType = new EquityHolderAttributeDTO();
                    paType.ParticipantAttributeId = pa.ParticipantAttributeId.ToInt();
                    paType.ParticipantAttributeName = pa.ParticipantAttributeName;
                    paType.ParticipantAttributeValues = new List<string>();
                    foreach (string value in pa.ParticipantAttributeValues)
                    {
                        paType.ParticipantAttributeValues.Add(value);
                    }
                    paMapping.Add(paType);
                }
                EVFPerformanceFactor.ParticipantAttributes = paMapping;
                EVFPerformanceFactors.Add(EVFPerformanceFactor);
            }

            return EVFPerformanceFactors;
        }

        [Trace]
        public int GetEVFPerformanceFactorsListCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_EXPECTED_VEST_FACTOR>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildEVFPerformanceFactorsListFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.EMS_EXPECTED_VEST_FACTORS.AsExpandable().Where(predicate)
                .Select(e => true).AsEnumerable().Count();

            return count;
        }

        [Trace]
        private Expression<Func<EMS_EXPECTED_VEST_FACTOR, bool>> BuildEVFPerformanceFactorsListFilterPredicate(Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_EXPECTED_VEST_FACTOR>();

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.EXPECTEDVESTFACTORID));
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].Select(x => x.ToString()).ToList();
                predicate = predicate.And(x => searchItems.Any(searchItem => x.AWARDTYPE.Contains(searchItem)));
            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime().Date;
                var endDate = filters["grantDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.GRANTDATE >= startDate && x.GRANTDATE <= endDate);
            }
            if (filters.ContainsKey("asOfDate") && filters["asOfDate"].Count == 2)
            {
                var startDate = filters["asOfDate"][0].ToDateTime().Date;
                var endDate = filters["asOfDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.ASOFDATE >= startDate && x.ASOFDATE <= endDate);
            }
            if (filters.ContainsKey("awardNumber") && filters["awardNumber"].Count > 0)
            {
                var searchItem = filters["awardNumber"].FirstOrDefault();
                predicate = predicate.And(x => x.AWARDNUMBER.ToLower().Contains(searchItem.ToLower()));
            }
            if (filters.ContainsKey("expectedVestFactor") && filters["expectedVestFactor"].Count > 0)
            {
                var searchItem = filters["expectedVestFactor"].FirstOrDefault();

                string digits = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(digits))
                {
                    var searchNumber = digits.ToDecimal();
                    predicate = predicate.And(x => x.EXPECTEDVESTFACTOR == searchNumber || (int)x.EXPECTEDVESTFACTOR == searchNumber);
                }
            }
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = (filters["planName"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var planNames =
                    context.BS__EMS_STOCK_OPTION_PLANS.Where(y => searchItem.Contains(y.STOCKOPTIONPLANNAME.Trim().ToUpper()))
                        .Select(y => y.STOCKOPTIONPLANID)
                        .ToList();
                var comparisonCodes = planNames.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.STOCKOPTIONPLANID ?? 0));
            }
            if (filters.ContainsKey("grantPackageCode") && filters["grantPackageCode"].Count > 0)
            {
                var searchItem = (filters["grantPackageCode"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var packageCodes =
                    context.BS__LOOKUP_VALUES.Where(y => searchItem.Contains(y.VALUE.Trim().ToUpper()) && y.COMPANYID == companyId)
                        .Select(y => y.LOOKUPID)
                        .ToList();
                var comparisonCodes = packageCodes.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.GRANTPACKAGECODEID ?? 0));
            }
            if (filters.ContainsKey("vestingDate") && filters["vestingDate"].Count == 2)
            {
                var startDate = filters["vestingDate"][0].ToDateTime().Date;
                var endDate = filters["vestingDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.VESTDATE >= startDate && x.VESTDATE <= endDate);
            }

            if (filters.ContainsKey("perfCycleName") && filters["perfCycleName"].Count > 0)
            {
                var searchItem = filters["perfCycleName"].FirstOrDefault()?.ToLower();

                var perfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(sc => sc.COMPANYID == companyId && sc.SCHEDULENAME.ToLower().Contains(searchItem))
                    .Select(sc => sc.PERFSCHEDULEID)
                    .ToList();

                predicate = predicate.And(x => perfCycleIds.Contains(x.PERFSCHEDULEID ?? 0));
            }
            if (filters.ContainsKey("metricName") && filters["metricName"].Count > 0)
            {
                var searchItem = filters["metricName"].FirstOrDefault()?.ToLower();

                var perfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(sc => sc.COMPANYID == companyId && sc.APPLYTOHYBRIDMODEL == "Y")
                    .Select(sc => sc.PERFSCHEDULEID)
                    .ToList();

                var metricIds = context.EMS_PERF_SEGMENT_METRICS
                    .Where(m => perfCycleIds.Contains(m.PERFSCHEDULEID) && (m.UNIQUEMETRICID + "-" + m.METRICNAME).ToLower().Contains(searchItem))
                    .Select(m => m.UNIQUEMETRICID)
                    .ToList();

                predicate = predicate.And(x => metricIds.Contains(x.METRIC ?? 0));
            }

            return predicate;
        }

        [Trace]
        private string ParseEVFPerformanceFactorsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "grantDate") return "GrantDate";
            if (sortCol == "asOfDate") return "ASOfDate";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "expectedVestFactor") return "ExpectedVestFactor";
            if (sortCol == "planName") return "PlanName";
            if (sortCol == "grantPackageCode") return "GrantPackageCode";
            if (sortCol == "vestingDate") return "VestDate";
            if (sortCol == "perfCycleName") return "PerfCycleName";
            if (sortCol == "metricName") return "MetricSortDetails";
            return "ExpectedVestFactor";
        }

        #endregion

        #region Expected Performance Factors

        [Trace]
        public ISaveResult SaveExpectedPerformanceFactor(ExpectedPerformanceFactor expectedPerformanceFactor, int userId=0)
        {
            var result = new SaveResult();
            var awardTypeTranslator = new AwardEnumTranslator();
            var awardType = expectedPerformanceFactor.AwardType.ToString(); ;
            int awardId;
            if (!string.IsNullOrEmpty(expectedPerformanceFactor.AwardNumber))
            {
                if (expectedPerformanceFactor.GrantPackageCodeId > 0)
                {
                    result.Errors.Add("You cannot attach and EPF value to a single award and a Grant Package Code at the same time." +
                                      "If you want to assign the EPF to one award, remove the reference to the Grant Package Code." +
                                      "If you want to assign the EPF to all awards witht the same Grant Package Code, remove the Award Number to 'Save.'");
                    return result;
                }
                awardId = GetEPFAwardId(awardType, expectedPerformanceFactor.AwardNumber, expectedPerformanceFactor.CompanyId);

                if (awardId == 0)
                {
                    result.Errors.Add("Award Number does not exist");
                    return result;
                }

                var performanceFactorId =
                    context.EMS_CE_PERFORMANCES.Where(
                        x =>
                            x.COMPANYID == expectedPerformanceFactor.CompanyId && x.AWARDTYPE == awardType &&
                            x.ASOFDATE == expectedPerformanceFactor.AsOfDate &&
                            x.GRANTDATE == expectedPerformanceFactor.GrantDate && x.AWARDID == awardId)
                        .Select(x => x.PERFORMANCEFACTORID)
                        .FirstOrDefault()
                        .ToInt();
                if (performanceFactorId > 0 && expectedPerformanceFactor.Id == 0)
                {
                    result.Errors.Add("Award Number already exists");
                    return result;
                }

                if (performanceFactorId > 0 && expectedPerformanceFactor.Id != 0)
                {
                    if (performanceFactorId != expectedPerformanceFactor.Id)
                    {
                        result.Errors.Add("Award Number already exists");
                        return result;
                    }
                }
            }
            else
            {
                var predicate = PredicateBuilder.True<EMS_CE_PERFORMANCE>();
                predicate =
                    predicate.And(x => x.COMPANYID == expectedPerformanceFactor.CompanyId && x.ASOFDATE == expectedPerformanceFactor.AsOfDate &&
                                       x.GRANTDATE == expectedPerformanceFactor.GrantDate && x.AWARDTYPE == awardType);
                predicate = expectedPerformanceFactor.GrantPackageCodeId > 0
                    ? predicate.And(x => x.GRANTPACKAGECODEID == expectedPerformanceFactor.GrantPackageCodeId)
                    : predicate.And(x => x.STOCKOPTIONPLANID == expectedPerformanceFactor.Plan);

                if (expectedPerformanceFactor.GrantPackageCodeId > 0)
                {
                    var performanceFactorId =
                        context.EMS_CE_PERFORMANCES.Where(predicate).AsExpandable()
                            .Select(x => x.PERFORMANCEFACTORID)
                            .FirstOrDefault()
                            .ToInt();
                    if (performanceFactorId > 0 && expectedPerformanceFactor.Id == 0)
                    {
                        result.Errors.Add("Duplicate Entry");
                        return result;
                    }
                }
            }

            result = PersistExpectedPerformanceFactor(expectedPerformanceFactor, expectedPerformanceFactor.Id == 0,userId);

            return result;
        }

        [Trace]
        public ISaveResult DeleteExpectedPerformanceFactor(int expectedPerformanceFactorId)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_CE_PERFORMANCES.FirstOrDefault(x => x.PERFORMANCEFACTORID == expectedPerformanceFactorId);
                if (entity == null)
                {
                    result.Errors.Add("Could not find the record to delete.");
                    return result;
                }
                context.EMS_CE_PERFORMANCES.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while deleting record.");
                Log.Error(ex, "Databae error while deleting record");
                return result;
            }
            return result;
        }

        [Trace]
        private SaveResult PersistExpectedPerformanceFactor(ExpectedPerformanceFactor expectedPerformanceFactor, bool createNew,int userId)
        {
            var result = new SaveResult();
            var awardType = expectedPerformanceFactor.AwardType.ToString();
            EMS_CE_PERFORMANCE entity;
            if (createNew)
            {
                entity = new EMS_CE_PERFORMANCE();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_EXPECTEDPERFFACTORID.nextval from dual").FirstOrDefault().ToInt();
                entity.PERFORMANCEFACTORID = key;
                entity.COMPANYID = expectedPerformanceFactor.CompanyId;
                result.CreatedIds.Add(key);
            }
            else
            {
                entity =
                    context.EMS_CE_PERFORMANCES.FirstOrDefault(
                        x => x.PERFORMANCEFACTORID == expectedPerformanceFactor.Id);
                if (entity == null)
                {
                    result.Errors.Add("Could not find Expected Performance Factor to update.");
                    return result;
                }
            }
            entity.AWARDTYPE = awardType;
            entity.ASOFDATE = expectedPerformanceFactor.AsOfDate;
            entity.GRANTDATE = expectedPerformanceFactor.GrantDate;
            entity.AWARDID = GetEPFAwardId(awardType, expectedPerformanceFactor.AwardNumber, expectedPerformanceFactor.CompanyId);
            entity.AWARDNUMBER = expectedPerformanceFactor.AwardNumber;
            entity.PERFORMANCEFACTOR = expectedPerformanceFactor.PerformanceFactor;
            entity.STOCKOPTIONPLANID = expectedPerformanceFactor.Plan;
            entity.GRANTPACKAGECODEID = expectedPerformanceFactor.GrantPackageCodeId;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = userId;
            entity.SOURCE_FLAG = "O"; // Source flag can be "O" or "P". O => evf from supplemental file or from UI. P => evf record set by importer. Hence, hard coding it to O. See column comments.
            entity.VESTDATE = (expectedPerformanceFactor.VestingDate == DateTime.MinValue || expectedPerformanceFactor.VestingDate == default) ? (DateTime?)null : expectedPerformanceFactor.VestingDate;
            entity.METRIC = expectedPerformanceFactor.MetricId;
            entity.PERFSCHEDULEID = expectedPerformanceFactor.PerfCycle;
            if (createNew)
            {
                context.EMS_CE_PERFORMANCES.Add(entity);

                foreach (var paMapping in expectedPerformanceFactor.ParticipantAttributes)
                {
                    foreach (var paValue in paMapping.ParticipantAttributeValues)
                    {
                        var performancePAMappingDb = new EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                        performancePAMappingDb.PERFORMANCEFACTORID = entity.PERFORMANCEFACTORID;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.ParticipantAttributeId;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paValue;
                        context.EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                    }
                };
            }
            else
            {
                //delete existing values for a specific participantID and EXPECTEDVESTFACTORID types and re-add
                var paMapped = context.EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Where(x => x.PERFORMANCEFACTORID == expectedPerformanceFactor.Id);

                foreach (var pa in expectedPerformanceFactor.ParticipantAttributes)
                {
                    var paMappingsToRemove = paMapped.Where(x => x.EQUITYHOLDERATTRIBUTEID == pa.ParticipantAttributeId);
                    context.EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING.RemoveRange(paMappingsToRemove);
                    context.SaveChangesAsync().GetAwaiter().GetResult();
                }

                foreach (var paMapping in expectedPerformanceFactor.ParticipantAttributes.SelectMany(mapping => mapping.ParticipantAttributeValues.Select(value => new { Mapping = mapping, Value = value })))
                {
                    var performancePAMappingDb = new EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                    performancePAMappingDb.PERFORMANCEFACTORID = expectedPerformanceFactor.Id;
                    performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.Mapping.ParticipantAttributeId;
                    performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paMapping.Value;
                    context.EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING.Add(performancePAMappingDb);
                }
            }
            try
            {
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while trying to save Performance Factor.");
                Log.Error(ex, "Databse error while trying to save Performance Factor");
            }
            return result;
        }

        [Trace]
        private int GetEPFAwardId(string awardType, string awardNumber, int companyId)
        {
            int awardId;
            if (awardType == "PNQ")
            {
                awardId =
                    context.BS__EMS_OPTION_GRANTS.Where(
                        x => x.COMPANYID == companyId && x.GRANTNUMBER == awardNumber)
                        .Select(x => x.GRANTID)
                        .FirstOrDefault().ToInt();
            }
            else
            {
                awardId =
                    context.EMS_RS_AWARDS.Where(
                        x => x.COMPANYID == companyId && x.AWARDNUMBER == awardNumber)
                        .Select(x => x.RSAWARDID)
                        .FirstOrDefault()
                        .ToInt();
            }
            return awardId;
        }

        [Trace]
        private List<ExpectedPerformanceFactor> QueryExpectedPerformanceFactors(int companyId, int? performanceFactorId, int pageSize, int page, Dictionary<string, List<string>> filters = null, string sortColumn = "GrantDate", bool sortDescending = false)
        {
            var expectedPerformanceFactors = new List<ExpectedPerformanceFactor>();
            var predicate = PredicateBuilder.True<EMS_CE_PERFORMANCE>();

            if (filters != null)
            {
                var filterPredicate = BuildEPFPerformanceFactorsListFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }
            var sortCol = ParseEPFPerformanceFactorsSortColumn(sortColumn);
            var awardsTypeTransalator = new AwardEnumTranslator();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (performanceFactorId.HasValue)
            {
                predicate = predicate.And(x => x.PERFORMANCEFACTORID == performanceFactorId.Value);
            }

            var entities = context.EMS_CE_PERFORMANCES.AsExpandable().Where(predicate).Select(
                    x => new
                    {
                        PerformanceFactorId = x.PERFORMANCEFACTORID,
                        AwardType = x.AWARDTYPE,
                        GrantDate = x.GRANTDATE,
                        AsOfDate = x.ASOFDATE,
                        AwardNumber = x.AWARDNUMBER,
                        PerformanceFactor = x.PERFORMANCEFACTOR,
                        StockIncentivePlanId = x.STOCKOPTIONPLANID,
                        PlanName = context.BS__EMS_STOCK_OPTION_PLANS.Where(p => p.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID.Value)
                            .Select(p => p.STOCKOPTIONPLANNAME)
                            .FirstOrDefault(),
                        GrantPackageCodeId = x.GRANTPACKAGECODEID,
                        GrantPackageCode = context.BS__LOOKUP_VALUES.Where(gc => gc.LOOKUPID == x.GRANTPACKAGECODEID.Value && gc.COMPANYID == companyId)
                            .Select(gc => gc.VALUE)
                            .FirstOrDefault(),
                        VestDate = x.VESTDATE,
                        Metric = x.METRIC,
                        PerfCycle = x.PERFSCHEDULEID,
                        PerfCycleName = context.EMS_PERF_SCHEDULES.Where(sc => sc.PERFSCHEDULEID == x.PERFSCHEDULEID).FirstOrDefault().SCHEDULENAME,
                        MetricSortDetails = context.EMS_PERF_SEGMENT_METRICS.Where(m => m.UNIQUEMETRICID == x.METRIC && x.PERFSCHEDULEID == m.PERFSCHEDULEID).Select(m => new { MetricName = m.METRICNAME, MetricNumber = m.UNIQUEMETRICID }).FirstOrDefault(),
                        MetricName = context.EMS_PERF_SEGMENT_METRICS.Where(m => m.UNIQUEMETRICID == x.METRIC && x.PERFSCHEDULEID == m.PERFSCHEDULEID).Select(m => m.UNIQUEMETRICID + "-" + m.METRICNAME).FirstOrDefault(),
                        ParticipantAttributes = context.EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING
                        .Where(y => y.PERFORMANCEFACTORID == x.PERFORMANCEFACTORID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList()
                    }
            );

            if (sortCol == "MetricSortDetails")
            {
                entities = sortDescending
                    ? entities.OrderByDescending(x => x.MetricSortDetails.MetricNumber).ThenByDescending(x => x.MetricSortDetails.MetricName)
                    : entities.OrderBy(x => x.MetricSortDetails.MetricNumber).ThenBy(x => x.MetricSortDetails.MetricName);
            }
            else
            {
                entities = entities.Sort(sortCol, sortDescending);
            }

            var materializedEntities = entities.Skip(pageSize * (page - 1)).Take(pageSize).ToList();

            foreach (var entity in materializedEntities)
            {
                var performanceFactor = new ExpectedPerformanceFactor();
                performanceFactor.Id = entity.PerformanceFactorId.ToInt();
                performanceFactor.AwardType = awardsTypeTransalator.TranslateAwardType(entity.AwardType);
                performanceFactor.GrantDate = entity.GrantDate.ToDateTime();
                performanceFactor.AsOfDate = entity.AsOfDate.ToDateTime();
                performanceFactor.AwardNumber = entity.AwardNumber;
                performanceFactor.PerformanceFactor = entity.PerformanceFactor.ToDecimal();
                performanceFactor.Plan = entity.StockIncentivePlanId.ToInt();
                performanceFactor.PlanName = entity.PlanName;
                performanceFactor.GrantPackageCodeId = entity.GrantPackageCodeId.ToInt();
                performanceFactor.GrantPackageCode = entity.GrantPackageCode;
                
                performanceFactor.VestingDate = entity.VestDate;
                performanceFactor.MetricNumber = entity.Metric;
                performanceFactor.MetricId = entity.Metric;
                performanceFactor.PerfCycle = entity.PerfCycle;
                performanceFactor.PerfCycleName = entity.PerfCycleName;
                performanceFactor.MetricName = entity.MetricName;

                var paMapping = new List<EquityHolderAttributeDTO>();
                foreach (var pa in entity.ParticipantAttributes)
                {
                    var paType = new EquityHolderAttributeDTO();
                    paType.ParticipantAttributeId = pa.ParticipantAttributeId.ToInt();
                    paType.ParticipantAttributeName = pa.ParticipantAttributeName;
                    paType.ParticipantAttributeValues = new List<string>();
                    foreach (string value in pa.ParticipantAttributeValues)
                    {
                        paType.ParticipantAttributeValues.Add(value);
                    }
                    paMapping.Add(paType);
                }
                performanceFactor.ParticipantAttributes = paMapping;
                expectedPerformanceFactors.Add(performanceFactor);
            }
            return expectedPerformanceFactors;
        }

        [Trace]
        public int GetEPFPerformanceFactorsListCount(int companyId, Dictionary<string, List<string>> filters = null)
        {
            var predicate = PredicateBuilder.True<EMS_CE_PERFORMANCE>();
            predicate = predicate.And(x => x.COMPANYID == companyId);

            if (filters != null)
            {
                var filterPredicate = BuildEPFPerformanceFactorsListFilterPredicate(filters, companyId);
                predicate = predicate.And(filterPredicate);
            }

            var count = context.EMS_CE_PERFORMANCES.AsExpandable().Where(predicate)
                .Select(e => true).AsEnumerable().Count();

            return count;
        }

        [Trace]
        private Expression<Func<EMS_CE_PERFORMANCE, bool>> BuildEPFPerformanceFactorsListFilterPredicate(Dictionary<string, List<string>> filters, int companyId)
        {
            var predicate = PredicateBuilder.True<EMS_CE_PERFORMANCE>();

            if (filters.ContainsKey("id") && filters["id"].Count > 0)
            {
                var searchItems = filters["id"].Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => searchItems.Contains(x.PERFORMANCEFACTORID));
            }
            if (filters.ContainsKey("awardType") && filters["awardType"].Count > 0)
            {
                var searchItems = filters["awardType"].Select(x => x.ToString()).ToList();
                predicate = predicate.And(x => searchItems.Any(searchItem => x.AWARDTYPE.Contains(searchItem)));
            }
            if (filters.ContainsKey("grantDate") && filters["grantDate"].Count == 2)
            {
                var startDate = filters["grantDate"][0].ToDateTime().Date;
                var endDate = filters["grantDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.GRANTDATE >= startDate && x.GRANTDATE <= endDate);
            }
            if (filters.ContainsKey("asOfDate") && filters["asOfDate"].Count == 2)
            {
                var startDate = filters["asOfDate"][0].ToDateTime().Date;
                var endDate = filters["asOfDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.ASOFDATE >= startDate && x.ASOFDATE <= endDate);
            }
            if (filters.ContainsKey("awardNumber") && filters["awardNumber"].Count > 0)
            {
                var searchItem = filters["awardNumber"].FirstOrDefault();
                predicate = predicate.And(x => x.AWARDNUMBER.ToLower().Contains(searchItem.ToLower()));
            }
            if (filters.ContainsKey("performanceFactor") && filters["performanceFactor"].Count > 0)
            {
                var searchItem = filters["performanceFactor"].FirstOrDefault();

                string digits = searchItem.WithoutLetters();
                if (!string.IsNullOrEmpty(digits))
                {
                    var searchNumber = digits.ToDecimal();
                    predicate = predicate.And(x => x.PERFORMANCEFACTOR == searchNumber || (int)x.PERFORMANCEFACTOR == searchNumber);
                }
            }
            if (filters.ContainsKey("planName") && filters["planName"].Count > 0)
            {
                var searchItem = (filters["planName"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var planNames =
                    context.BS__EMS_STOCK_OPTION_PLANS.Where(y => searchItem.Contains(y.STOCKOPTIONPLANNAME.Trim().ToUpper()))
                        .Select(y => y.STOCKOPTIONPLANID)
                        .ToList();
                var comparisonCodes = planNames.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.STOCKOPTIONPLANID ?? 0));
            }
            if (filters.ContainsKey("grantPackageCode") && filters["grantPackageCode"].Count > 0)
            {
                var searchItem = (filters["grantPackageCode"] as List<string>).Select(x => x.Trim().ToUpper()).ToList();
                var packageCodes =
                    context.BS__LOOKUP_VALUES.Where(y => searchItem.Contains(y.VALUE.Trim().ToUpper()) && y.COMPANYID == companyId)
                        .Select(y => y.LOOKUPID)
                        .ToList();
                var comparisonCodes = packageCodes.Select(x => x.ToDecimal()).ToList();
                predicate = predicate.And(x => comparisonCodes.Contains(x.GRANTPACKAGECODEID ?? 0));
            }
            if (filters.ContainsKey("vestingDate") && filters["vestingDate"].Count == 2)
            {
                var startDate = filters["vestingDate"][0].ToDateTime().Date;
                var endDate = filters["vestingDate"][1].ToDateTime().Date;
                predicate = predicate.And(x => x.VESTDATE >= startDate && x.VESTDATE <= endDate);
            }

            if (filters.ContainsKey("perfCycleName") && filters["perfCycleName"].Count > 0)
            {
                var searchItem = filters["perfCycleName"].FirstOrDefault()?.ToLower();

                var perfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(sc => sc.COMPANYID == companyId && sc.SCHEDULENAME.ToLower().Contains(searchItem))
                    .Select(sc => sc.PERFSCHEDULEID)
                    .ToList();

                predicate = predicate.And(x => perfCycleIds.Contains(x.PERFSCHEDULEID ?? 0));
            }
            if (filters.ContainsKey("metricName") && filters["metricName"].Count > 0)
            {
                var searchItem = filters["metricName"].FirstOrDefault()?.ToLower();

                var perfCycleIds = context.EMS_PERF_SCHEDULES
                    .Where(sc => sc.COMPANYID == companyId && sc.APPLYTOHYBRIDMODEL == "Y")
                    .Select(sc => sc.PERFSCHEDULEID)
                    .ToList();

                var metricIds = context.EMS_PERF_SEGMENT_METRICS
                    .Where(m => perfCycleIds.Contains(m.PERFSCHEDULEID) && (m.UNIQUEMETRICID + "-" + m.METRICNAME).ToLower().Contains(searchItem))
                    .Select(m => m.UNIQUEMETRICID)
                    .ToList();

                predicate = predicate.And(x => metricIds.Contains(x.METRIC ?? 0));
            }

            return predicate;
        }

        [Trace]
        private string ParseEPFPerformanceFactorsSortColumn(string sortCol)
        {
            // translate JS column defs to EF anon projection sort keys
            if (sortCol == "awardType") return "AwardType";
            if (sortCol == "grantDate") return "GrantDate";
            if (sortCol == "asOfDate") return "ASOfDate";
            if (sortCol == "awardNumber") return "AwardNumber";
            if (sortCol == "performanceFactor") return "PerformanceFactor";
            if (sortCol == "planName") return "PlanName";
            if (sortCol == "grantPackageCode") return "GrantPackageCode";
            if (sortCol == "vestingDate") return "VestDate";
            if (sortCol == "perfCycleName") return "PerfCycleName";
            if (sortCol == "metricName") return "MetricSortDetails";
            return "PerformanceFactor";
        }
        #endregion

        #region Performance Flags

        [Trace]
        public ISaveResult SavePerformanceFlag(PerformanceFlag performanceFlag)
        {
            var result = new SaveResult();
            var translator = new AwardEnumTranslator();
            string awardType;
            if (performanceFlag.AwardType.HasValue)
            {
                awardType = translator.TranslateAwardType(performanceFlag.AwardType.Value, "");
            }
            else
            {
                awardType = null;
            }
            var awardId = GetPerformanceFlagAwardId(awardType, performanceFlag.AwardNumber, performanceFlag.CompanyId);

            if (awardId > 0 && performanceFlag.PlanId == 0 && performanceFlag.GrantDate == default(DateTime))
            {
                result.Errors.Add("Either a valid award number or a grant date or a plan should be selected to set the performance flag");
                return result;
            }

            if (awardId == 0 && !string.IsNullOrEmpty(awardType))
            {
                result.Errors.Add("Please enter a valid award number along with award type.");
                return result;
            }

            result = PersistPerformanceFlag(performanceFlag);
            return result;
        }

        [Trace]
        private SaveResult PersistPerformanceFlag(PerformanceFlag performanceFlag)
        {
            var result = new SaveResult();
            var translator = new AwardEnumTranslator();
            var accountingTranslator = new AccountingEnumTranslator();
            string awardType;
            if (performanceFlag.AwardType.HasValue)
            {
                awardType = translator.TranslateAwardType(performanceFlag.AwardType.Value, "");
            }
            else
            {
                awardType = null;
            }
            EMS_PERFORMANCE_FLAG entity;
            if (performanceFlag.Id == 0)
            {
                entity = new EMS_PERFORMANCE_FLAG();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_PERF_FLAG.NEXTVAL from DUAL").FirstOrDefault();
                entity.PERFORMANCEFLAGID = key;
                entity.COMPANYID = performanceFlag.CompanyId;
                result.CreatedIds.Add(key.ToInt());
            }
            else
            {
                entity =
                    context.EMS_PERFORMANCE_FLAGS.FirstOrDefault(
                        x => x.PERFORMANCEFLAGID == performanceFlag.Id);
                if (entity == null)
                {
                    result.Errors.Add("Could not find Expected Performance Factor to update.");
                    return result;
                }
            }
            entity.COMPANYID = performanceFlag.CompanyId;
            entity.AWARDID = GetPerformanceFlagAwardId(awardType, performanceFlag.AwardNumber, performanceFlag.CompanyId);
            entity.AWARDTYPE = awardType;
            entity.AWARDNUMBER = performanceFlag.AwardNumber;
            entity.STOCKOPTIONPLANID = performanceFlag.PlanId;
            entity.GRANTDATE = performanceFlag.GrantDate;
            entity.ASOFDATE = performanceFlag.AsOfDate;
            entity.CYCLEDATE = (performanceFlag.CycleDate == DateTime.MinValue || performanceFlag.CycleDate == default) ? (DateTime?)null : performanceFlag.CycleDate;
            entity.METRIC = performanceFlag.Metric;
            entity.FLAG = accountingTranslator.TranslatePerformanceFlagType(performanceFlag.Flag);
            try
            {
                if (performanceFlag.Id == 0)
                {
                    context.EMS_PERFORMANCE_FLAGS.Add(entity);
                }

                if (performanceFlag.Id == 0)
                {
                    foreach (var paMapping in performanceFlag.ParticipantAttributes)
                    {
                        foreach (var paValue in paMapping.ParticipantAttributeValues)
                        {
                            var performancePAMappingDb = new EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                            performancePAMappingDb.EMSPERFORMANCEFLAGID = entity.PERFORMANCEFLAGID;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.ParticipantAttributeId;
                            performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paValue;
                            context.EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS.Add(performancePAMappingDb);
                            context.SaveChanges();
                        }
                    }
                }
                else
                {
                    //delete existing values for a specific participantID and EXPECTEDVESTFACTORID types and re-add
                    var paMapped = context.EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS.Where(x => x.EMSPERFORMANCEFLAGID == performanceFlag.Id);

                    foreach (var pa in performanceFlag.ParticipantAttributes)
                    {
                        var paMappingsToRemove = paMapped.Where(x => x.EQUITYHOLDERATTRIBUTEID == pa.ParticipantAttributeId);
                        context.EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS.RemoveRange(paMappingsToRemove);
                        context.SaveChangesAsync().GetAwaiter().GetResult();
                    }

                    foreach (var paMapping in performanceFlag.ParticipantAttributes.SelectMany(mapping => mapping.ParticipantAttributeValues.Select(value => new { Mapping = mapping, Value = value })))
                    {
                        var performancePAMappingDb = new EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING();
                        performancePAMappingDb.EMSPERFORMANCEFLAGID = performanceFlag.Id;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEID = paMapping.Mapping.ParticipantAttributeId;
                        performancePAMappingDb.EQUITYHOLDERATTRIBUTEVALUE = paMapping.Value;
                        context.EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS.Add(performancePAMappingDb);
                    }
                }
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error trying to create performance flag.");
                Log.Error(ex, "Database error trying to create performance flag.");
            }
            return result;
        }

        [Trace]
        private int GetPerformanceFlagAwardId(string awardType, string awardNumber, int companyId)
        {
            int awardId;
            if (awardType == "PNQ" && awardNumber != "")
            {
                awardId =
                    context.BS__EMS_OPTION_GRANTS.Where(
                        x =>
                            x.COMPANYID == companyId && x.OPTIONTYPECODE == awardType &&
                            x.GRANTNUMBER == awardNumber)
                        .Select(x => x.GRANTID)
                        .FirstOrDefault()
                        .ToInt();
            }
            else if ((awardType == "PSS" || awardType == "PSU") && awardNumber != "")
            {
                awardId =
                    context.EMS_RS_AWARDS.Where(
                        x =>
                            x.COMPANYID == companyId && x.RESTRICTEDSTOCKTYPECODE == awardType &&
                            x.AWARDNUMBER == awardNumber)
                        .Select(x => x.RSAWARDID)
                        .FirstOrDefault()
                        .ToInt();
            }
            else if (awardType == "PIU" && awardNumber != "")
            {
                awardId =
                    context.EMS_RS_AWARDS.Where(
                        x =>
                            x.COMPANYID == companyId && x.RESTRICTEDSTOCKTYPECODE == awardType &&
                            x.AWARDNUMBER == awardNumber &&
                            x.PIUVESTINGTYPE == "P")
                        .Select(x => x.RSAWARDID)
                        .FirstOrDefault()
                        .ToInt();
            }
            else
            {
                awardId = 0;
            }
            return awardId;
        }

        [Trace]
        public ISaveResult DeletePerformanceFlag(int PerformanceFlagId)
        {
            var result = new SaveResult();
            try
            {
                var entity =
                    context.EMS_PERFORMANCE_FLAGS.FirstOrDefault(x => x.PERFORMANCEFLAGID == PerformanceFlagId);
                if (entity == null)
                {
                    result.Errors.Add("Could not find record to delete");
                    return result;
                }
                context.EMS_PERFORMANCE_FLAGS.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while trying to save changes");
                Log.Error(ex, "Database error while trying to save changes");
            }
            return result;
        }

        [Trace]
        private List<PerformanceFlag> QueryExpectedPerformanceFlags(int companyId, int? performanceFlagsId)
        {
            var performanceFlags = new List<PerformanceFlag>();
            var predicate = PredicateBuilder.True<EMS_PERFORMANCE_FLAG>();
            var awardsTypeTransalator = new AwardEnumTranslator();
            var accountingTranslator = new AccountingEnumTranslator();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (performanceFlagsId.HasValue)
            {
                predicate = predicate.And(x => x.PERFORMANCEFLAGID == performanceFlagsId.Value);
            }

            var entities = context.EMS_PERFORMANCE_FLAGS.AsExpandable().Where(predicate).Select(
                    x => new
                    {
                        PerformanceFlagId = x.PERFORMANCEFLAGID,
                        AwardType = x.AWARDTYPE,
                        AwardNumber = x.AWARDNUMBER,
                        StockIncentivePlanId = x.STOCKOPTIONPLANID,
                        GrantDate = x.GRANTDATE,
                        Flag = x.FLAG,
                        AsOfDate = x.ASOFDATE,
                        Metric = x.METRIC,
                        CycleDate = x.CYCLEDATE,
                        ParticipantAttributes = context.EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS
                        .Where(y => y.EMSPERFORMANCEFLAGID == x.PERFORMANCEFLAGID)
                        .Join(context.EMS_EQUITYHOLDER_ATTRIBUTE,
                        paMapping => paMapping.EQUITYHOLDERATTRIBUTEID,
                        participantAttribute => participantAttribute.ID,
                        (paMapping, participantAttribute) => new
                        {
                            paMapping,
                            participantAttribute
                        })
                        .GroupBy(joiningResult => joiningResult.paMapping.EQUITYHOLDERATTRIBUTEID,
                        (key, group) => new
                        {
                            ParticipantAttributeId = key,
                            ParticipantAttributeName = group.Select(y => y.participantAttribute.ATTRIBUTENAME).FirstOrDefault(),
                            ParticipantAttributeValues = group.Select(y => y.paMapping.EQUITYHOLDERATTRIBUTEVALUE).ToList()
                        }).ToList(),
                        PlanName = context.BS__EMS_STOCK_OPTION_PLANS.Where(y => y.STOCKOPTIONPLANID == x.STOCKOPTIONPLANID).Select(y => y.STOCKOPTIONPLANNAME).FirstOrDefault()
                    }
                );

            foreach (var entity in entities.ToList())
            {
                var performanceFlag = new PerformanceFlag();
                performanceFlag.Id = entity.PerformanceFlagId.ToInt();
                if (entity.AwardType != null)
                {
                    performanceFlag.AwardType = awardsTypeTransalator.TranslateAwardType(entity.AwardType);
                }
                performanceFlag.AwardNumber = entity.AwardNumber;
                performanceFlag.PlanId = entity.StockIncentivePlanId.ToDecimal();
                performanceFlag.GrantDate = entity.GrantDate;
                performanceFlag.AsOfDate = entity.AsOfDate;
                performanceFlag.Flag = accountingTranslator.TranslatePerformanceFlagType(entity.Flag);
                performanceFlag.PlanName = entity.PlanName;
                performanceFlag.Metric = entity.Metric;
                performanceFlag.CycleDate = entity.CycleDate;
                var paMapping = new List<EquityHolderAttributeDTO>();
                foreach (var pa in entity.ParticipantAttributes)
                {
                    var paType = new EquityHolderAttributeDTO();
                    paType.ParticipantAttributeId = pa.ParticipantAttributeId.ToInt();
                    paType.ParticipantAttributeName = pa.ParticipantAttributeName;
                    paType.ParticipantAttributeValues = new List<string>();
                    foreach (string value in pa.ParticipantAttributeValues)
                    {
                        paType.ParticipantAttributeValues.Add(value);
                    }
                    paMapping.Add(paType);
                }
                performanceFlag.ParticipantAttributes = paMapping;
                performanceFlags.Add(performanceFlag);
            }
            return performanceFlags;
        }

        #endregion

        #region FAS123R Setup

        [Trace]
        public AccountingSetup GetAccountingSetupDetails(int companyId)
        {
            var accountingSetup = new AccountingSetup();

            var entity = context.BS__EMS_COMPANIES.Where(x => x.COMPANYID == companyId).Select(
                x => new
                {
                    SFAS123REffectiveDate = x.SFAS123REFFECTIVEDATE,
                    Pre123RForfeitureMethod = x.PRE123RFORFEITURETREATMENT,
                    ReturnForfCreditAfterSPO = x.RETURNFORFCREDITAFTERSPO,
                    TransitionMethod = x.TRANSITIONMETHOD,
                    CalculatedValueMethod = x.PREFASEXPVALMETHOD,
                    ApicPoolCalculationMethod = x.APICCALCMETHOD,
                    UseTaxBenefitInCalculation = x.USEENTIRETAXBENEFITINCEDLTN,
                    IgnoreCETaxBenefit = x.IGNOREIFRSTAXBENEFIT,
                    DefaultPercentage = x.DEFAULTEPFPERCENTAGE,
                    UseFIFOForExpenseReversal = x.USEFIFO4EXPENSEREVERSAL,
                    UseHyperbolicForfCalc = x.USEHYPERBOLICFORFCALC,
                    DefaultEffectiveTaxRate = x.FEDTAXBRACKET,
                    UseSalePriceOnExcerciseReporting = x.USESALEPRICEONPROXYREPORTS,
                    DtaTaxReversalAsOf = x.DTAREVERSALTAXRATEASOF,
                    AsuAdoptionDate = x.ASU201609ADOPTIONDATE,
                    Asu201807Date = x.ASU201807ADOPTIONDATE,
                    IntrinsicValueForAwardValuation = x.INTRINSICVAL4LIABAWARDS,
                    ForfeitureMethod = x.USEHYPERBOLICFORFCALC,
                    ParticipantAttributeId = x.PARTICIPANTATTRIBUTEID
                }).FirstOrDefault();
            if (entity != null)
            {
                var translator = new AccountingEnumTranslator();
                accountingSetup.CompanyId = companyId;
                accountingSetup.SFAS123REffectiveDate = entity.SFAS123REffectiveDate;
                accountingSetup.Pre123RForfeitureMethod = entity.Pre123RForfeitureMethod != null ?
                    (Pre123RForfeitureMethod?)translator.TranslatePre123RForfeitureMethod(entity.Pre123RForfeitureMethod) : Pre123RForfeitureMethod.Actual;
                accountingSetup.ReturnForfCreditAfterSPO = entity.ReturnForfCreditAfterSPO == "Y";
                accountingSetup.TransitionMethod = entity.TransitionMethod != null ?
                    (TransitionMethod?)translator.TranslateTransitionMethod(entity.TransitionMethod) : TransitionMethod.ModifiedProspectiveApplication;
                accountingSetup.PreAdoptionExpenseRecognized = entity.CalculatedValueMethod != null;

                accountingSetup.CalculatedValueMethod = accountingSetup.PreAdoptionExpenseRecognized
                    ? (PreAdoptionExpenseMethod?)translator.TranslateAdoptionExpenseMethod(entity.CalculatedValueMethod)
                    : null;
                accountingSetup.ApicPoolCalculationMethod = entity.ApicPoolCalculationMethod != null ?
                    (APICPoolCalculationMethod?)translator.TranslateAPICPoolCalculationMethod(entity.ApicPoolCalculationMethod) : APICPoolCalculationMethod.Regular;
                accountingSetup.UseTaxBenefitInCalculation = entity.UseTaxBenefitInCalculation == "Y";
                accountingSetup.IgnoreCETaxBenefit = entity.IgnoreCETaxBenefit == "Y";
                accountingSetup.DefaultPercentage = entity.DefaultPercentage ?? 100;
                accountingSetup.UseFIFOForExpenseReversal = entity.UseFIFOForExpenseReversal == "Y";
                accountingSetup.IsPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
                accountingSetup.UseHyperbolicForfCalc = accountingSetup.IsPerformanceHybridEnabled ? false : entity.UseHyperbolicForfCalc == "Y";
                accountingSetup.ForfeitureMethod = (ForfeitureMethod)translator.TranslateForfeitureMethod(entity.ForfeitureMethod);
                accountingSetup.DefaultEffectiveTaxRate = entity.DefaultEffectiveTaxRate.ToDecimal();
                accountingSetup.UseSalePriceOnExcerciseReporting = entity.UseSalePriceOnExcerciseReporting == "Y";
                accountingSetup.DtaTaxReversalAsOf = entity.DtaTaxReversalAsOf != null
                    ? (DTAReversalCalculation?)translator.TranslateDTAReversalCalculation(entity.DtaTaxReversalAsOf)
                    : DTAReversalCalculation.TaxRateAsOfPeriodEndDate;
                accountingSetup.AsuAdoptionDate = entity.AsuAdoptionDate;
                accountingSetup.Asu201807Date = entity.Asu201807Date;
                accountingSetup.IntrinsicValueForAwardValuation = entity.IntrinsicValueForAwardValuation == "Y";
                accountingSetup.ParticipantAttributesFRCalculation = context.EMS_EQUITYHOLDER_ATTRIBUTE
                    .Where(x => x.COMPANYID == companyId && x.ID == entity.ParticipantAttributeId)
                    .Select(x => x.ATTRIBUTENAME)
                    .FirstOrDefault();
            }

            return accountingSetup;
        }

        [Trace]
        public ISaveResult SaveAccountingSetup(AccountingSetup accountingSetupDetails)
        {
            var result = new SaveResult();
            var translator = new AccountingEnumTranslator();
            var entity = context.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == accountingSetupDetails.CompanyId);
            if (entity == null)
            {
                result.Errors.Add("Could not find Company");
                return result;
            }
            entity.SFAS123REFFECTIVEDATE = accountingSetupDetails.SFAS123REffectiveDate;
            entity.PRE123RFORFEITURETREATMENT = translator.TranslatePre123RForfeitureMethod(accountingSetupDetails.Pre123RForfeitureMethod);
            entity.RETURNFORFCREDITAFTERSPO = accountingSetupDetails.ReturnForfCreditAfterSPO ? "Y" : "N";
            entity.TRANSITIONMETHOD = translator.TranslateTransitionMethod(accountingSetupDetails.TransitionMethod);
            //entity.EXPENSENETILLSETTLED = accountingSetupDetails.PreAdoptionExpenseRecognized ? "Y" : "N";
            entity.PREFASEXPVALMETHOD = accountingSetupDetails.CalculatedValueMethod != null ?
                translator.TranslateAdoptionExpenseMethod(accountingSetupDetails.CalculatedValueMethod) : null;
            entity.APICCALCMETHOD =
                translator.TranslateAPICPoolCalculationMethod(accountingSetupDetails.ApicPoolCalculationMethod);
            entity.USEENTIRETAXBENEFITINCEDLTN = accountingSetupDetails.UseTaxBenefitInCalculation ? "Y" : "N";
            entity.IGNOREIFRSTAXBENEFIT = accountingSetupDetails.IgnoreCETaxBenefit ? "Y" : "N";
            entity.USEFIFO4EXPENSEREVERSAL = accountingSetupDetails.UseFIFOForExpenseReversal ? "Y" : "N";
            entity.DEFAULTEPFPERCENTAGE = accountingSetupDetails.DefaultPercentage;
            entity.USEHYPERBOLICFORFCALC = accountingSetupDetails.IsPerformanceHybridEnabled ? translator.TranslateForfeitureMethod(accountingSetupDetails.ForfeitureMethod) : accountingSetupDetails.UseHyperbolicForfCalc ? "Y" : "N";
            entity.FEDTAXBRACKET = accountingSetupDetails.DefaultEffectiveTaxRate;
            entity.USESALEPRICEONPROXYREPORTS = accountingSetupDetails.UseSalePriceOnExcerciseReporting ? "Y" : "N";
            entity.DTAREVERSALTAXRATEASOF =
                translator.TranslateDTAReversalCalculation(accountingSetupDetails.DtaTaxReversalAsOf);
            entity.INTRINSICVAL4LIABAWARDS = accountingSetupDetails.IntrinsicValueForAwardValuation ? "Y" : "N";
            entity.ASU201609ADOPTIONDATE = accountingSetupDetails.AsuAdoptionDate;
            entity.ASU201807ADOPTIONDATE = accountingSetupDetails.Asu201807Date;
            entity.PARTICIPANTATTRIBUTEID = context.EMS_EQUITYHOLDER_ATTRIBUTE.Where(
                            x => x.COMPANYID == accountingSetupDetails.CompanyId && x.ATTRIBUTENAME == accountingSetupDetails.ParticipantAttributesFRCalculation)
                            .Select(x => x.ID)
                            .FirstOrDefault().ToInt();

            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while saving changes.");
                Log.Error(ex, "Database error while saving changes.");
            }
            return result;
        }
        #endregion

        #region Fiscal Period Setup

        [Trace]
        public ISaveResult SaveFiscalPeriod(FiscalPeriod fiscalPeriod, int companyId, bool createNew)
        {
            var result = new SaveResult();
            var translator = new AccountingEnumTranslator();
            EMS_FISCAL_PERIOD entity;
            if (createNew)
            {
                entity = new EMS_FISCAL_PERIOD();
                var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_FISCAL_PERIOD.NEXTVAL FROM DUAL").FirstOrDefault();
                entity.COMPANYID = companyId;
                result.CreatedIds.Add(key.ToInt());
                entity.FISCALPERIODID = key.ToInt();
            }
            else
            {
                entity =
                    context.EMS_FISCAL_PERIOD.FirstOrDefault(
                        x => x.COMPANYID == companyId && x.FISCALPERIODID == fiscalPeriod.Id);
            }
            if (entity == null)
            {
                result.Errors.Add("Could not find Fiscal period to update");
                return result;
            }
            entity.FISCALPERIODCODE = fiscalPeriod.FiscalPeriodCode;
            entity.FISCALPERIODSTART = fiscalPeriod.StartDate;
            entity.FISCALPERIODEND = fiscalPeriod.EndDate;
            entity.MONTHQUARTERFLAG = translator.TranslateFiscalPeriodFrequency(fiscalPeriod.FiscalPeriodFrequency);
            if (createNew)
            {
                try
                {
                    context.EMS_FISCAL_PERIOD.Add(entity);
                }
                catch (Exception ex)
                {
                    result.Errors.Add("Database error while adding new fiscal period.");
                    Log.Error(ex, "Database error while adding new fiscal period.");
                    return result;
                }
            }
            result.RecordsChanged += context.SaveChanges();
            return result;
        }

        [Trace]
        public ISaveResult DeleteFiscalPeriod(int fiscalPeriodId)
        {
            var result = new SaveResult();
            var entity = context.EMS_FISCAL_PERIOD.FirstOrDefault(x => x.FISCALPERIODID == fiscalPeriodId);
            if (entity == null)
            {
                result.Errors.Add("Could not find fiscal period to delete");
                return result;
            }
            try
            {
                context.EMS_FISCAL_PERIOD.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while trying to delete the record");
                Log.Error(ex, "Database error while trying to delete the record");
            }
            return result;
        }

        [Trace]
        private List<FiscalPeriod> QueryFiscalPeriod(int companyId, int? fiscalPeriodId)
        {
            var fiscalPeriods = new List<FiscalPeriod>();
            var predicate = PredicateBuilder.True<EMS_FISCAL_PERIOD>();
            var translator = new AccountingEnumTranslator();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (fiscalPeriodId.HasValue)
            {
                predicate = predicate.And(x => x.FISCALPERIODID == fiscalPeriodId);
            }
            var entities = context.EMS_FISCAL_PERIOD.Where(predicate).AsExpandable().Select(
                x => new
                {
                    Id = x.FISCALPERIODID,
                    CompanyId = x.COMPANYID,
                    StartDate = x.FISCALPERIODSTART,
                    EndDate = x.FISCALPERIODEND,
                    Code = x.FISCALPERIODCODE,
                    Frequency = x.MONTHQUARTERFLAG
                }
                );
            foreach (var entity in entities.ToList())
            {
                var fiscalPeriod = new FiscalPeriod();
                fiscalPeriod.Id = entity.Id.ToInt();
                fiscalPeriod.CompanyId = entity.CompanyId.ToInt();
                fiscalPeriod.StartDate = entity.StartDate.ToDateTime();
                fiscalPeriod.EndDate = entity.EndDate.ToDateTime();
                fiscalPeriod.FiscalPeriodCode = entity.Code;
                fiscalPeriod.FiscalPeriodFrequency = translator.TranslateFiscalPeriodFrequency(entity.Frequency);
                fiscalPeriods.Add(fiscalPeriod);
            }
            return fiscalPeriods;
        }



        #endregion


        #region Tax Entity Setup

        [Trace]
        public ISaveResult SaveTaxEntity(TaxEntity taxEntity, int companyId, bool createNew)
        {
            var result = new SaveResult();

            var entity = context.EMS_TAX_ENTITIES.FirstOrDefault(
                x => x.COMPANYID == companyId && x.TAXENTITYID == taxEntity.Id);
            if (createNew)
            {
                entity =
                    context.EMS_TAX_ENTITIES.FirstOrDefault(
                        x => x.COMPANYID == companyId && x.TAXENTITYCODE == taxEntity.TaxEntityCode);
                if (entity == null)
                {
                    entity = new EMS_TAX_ENTITY();
                    var key = context.Database.SqlQuery<long>("SELECT SEQ_EMS_TAX_ENTITY.NEXTVAL FROM DUAL").FirstOrDefault();
                    entity.TAXENTITYID = key.ToInt();
                    result.CreatedIds.Add(key.ToInt());
                    entity.COMPANYID = companyId;
                }
                else
                {
                    result.Errors.Add("Tax Entity with the same tax code already exists.");
                    return result;
                }
            }
            else
            {
                if (entity == null)
                {
                    result.Errors.Add("Tax Entity does not exist.");
                    return result;
                }
            }
            if (taxEntity.CorporateDefault)
            {
                ClearTaxEntityDefaults(companyId);
            }
            entity.DEFAULTFLAG = taxEntity.CorporateDefault ? "Y" : "N";
            entity.TAXENTITYCODE = taxEntity.TaxEntityCode;
            entity.TAXENTITYDESCRIPTION = taxEntity.TaxEntityDescription;
            entity.LASTMODDATETIME = DateTime.Now;
            entity.LASTMODUSERID = taxEntity.LastModUserId;
            try
            {
                if (createNew)
                {
                    context.EMS_TAX_ENTITIES.Add(entity);
                }
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error occured while saving tax entity.");
                Log.Error(ex, "Database error adding while saving tax entity");
                return result;
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxEntity(int taxEntityId)
        {
            var result = new SaveResult();
            var entity = context.EMS_TAX_ENTITIES.FirstOrDefault(x => x.TAXENTITYID == taxEntityId);
            if (entity == null)
            {
                result.Errors.Add("Could not find tax entity to delete");
                return result;
            }
            try
            {
                context.EMS_TAX_ENTITIES.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while deleting tax entity.");
                Log.Error(ex, "Database error while deleting tax entity.");
                return result;
            }

            return result;
        }

        [Trace]
        public ISaveResult SaveTaxEntityRate(TaxEntityRate taxEntityRate)
        {
            var result = new SaveResult();
            var entity =
                context.EMS_TAX_ENTITY_RATES.FirstOrDefault(
                    x => x.TAXENTITYID == taxEntityRate.TaxEntityId && x.ASOFDATE == taxEntityRate.AsOfDate);
            if (entity == null)
            {
                result.Errors.Add("Unable to find tax entity rate to update");
                return result;
            }
            entity.ASOFDATE = taxEntityRate.AsOfDate;
            entity.TAXENTITYID = taxEntityRate.TaxEntityId;
            entity.EFFECTIVETAXRATE = taxEntityRate.StatutoryTaxRate;
            entity.TAXDEDUCTIONALLOWED = taxEntityRate.TaxDeductionAllowed ? "Y" : "N";
            entity.NOLPOSITION = taxEntityRate.NOLPosition ? "Y" : "N";
            entity.LASTMODUSERID = taxEntityRate.LastModUserId;
            entity.LASTMODDATETIME = DateTime.Now;
            try
            {
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error updating tax entity.");
                Log.Error(ex, "Error updating tax entity rate");
                return result;
            }

            return result;

        }

        [Trace]
        public ISaveResult CreateTaxEntityRate(TaxEntityRate taxEntityRate)
        {
            var result = new SaveResult();
            var entity =
                context.EMS_TAX_ENTITY_RATES.FirstOrDefault(
                    x =>
                        x.ASOFDATE == taxEntityRate.AsOfDate && x.TAXENTITYID == taxEntityRate.TaxEntityId &&
                        x.EFFECTIVETAXRATE == taxEntityRate.StatutoryTaxRate);
            if (entity != null)
            {
                result.Errors.Add("Tax Rate with the same as of date and tax rate exists under this tax entity.");
                return result;
            }
            entity = new EMS_TAX_ENTITY_RATE();
            entity.ASOFDATE = taxEntityRate.AsOfDate;
            entity.TAXENTITYID = taxEntityRate.TaxEntityId;
            entity.EFFECTIVETAXRATE = taxEntityRate.StatutoryTaxRate;
            entity.TAXDEDUCTIONALLOWED = taxEntityRate.TaxDeductionAllowed ? "Y" : "N";
            entity.NOLPOSITION = taxEntityRate.NOLPosition ? "Y" : "N";
            entity.LASTMODUSERID = taxEntityRate.LastModUserId;
            entity.LASTMODDATETIME = DateTime.Now;
            try
            {
                context.EMS_TAX_ENTITY_RATES.Add(entity);
                result.RecordsChanged += context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Error creating tax entity.");
                Log.Error(ex, "Error creating tax entity rate");
                return result;
            }

            return result;
        }

        [Trace]
        public ISaveResult DeleteTaxEntityRate(int taxEntityId, DateTime asOfDate)
        {
            var result = new SaveResult();
            asOfDate = asOfDate.ToShortDateString().ToDateTime();
            var entity = context.EMS_TAX_ENTITY_RATES.FirstOrDefault(x => x.TAXENTITYID == taxEntityId && x.ASOFDATE == asOfDate);
            if (entity == null)
            {
                result.Errors.Add("Could not find tax entity rate to delete");
                return result;
            }
            try
            {
                context.EMS_TAX_ENTITY_RATES.Remove(entity);
                result.RecordsChanged = context.SaveChanges();
            }
            catch (Exception ex)
            {
                result.Errors.Add("Database error while trying to delete tax entity rate");
                Log.Error(ex, "Database error while deleting tax entity rate: {ExceptionMessage}", ex.Message);
                return result;
            }
            return result;
        }

        [Trace]
        private void ClearTaxEntityDefaults(int companyId)
        {
            var entities = context.EMS_TAX_ENTITIES.Where(x => x.COMPANYID == companyId);
            foreach (var entity in entities.ToList())
            {
                entity.DEFAULTFLAG = "N";
            }
            context.SaveChanges();
        }

        [Trace]
        private List<TaxEntity> QueryTaxEntity(int companyId, int? taxEntityId)
        {

            var taxEntities = new List<TaxEntity>();
            var predicate = PredicateBuilder.True<EMS_TAX_ENTITY>();
            predicate = predicate.And(x => x.COMPANYID == companyId);
            if (taxEntityId.HasValue)
            {
                predicate = predicate.And(x => x.TAXENTITYID == taxEntityId.Value);
            }
            var enities = context.EMS_TAX_ENTITIES.Where(predicate).AsExpandable().Select(
                x => new
                {
                    Id = x.TAXENTITYID,
                    Code = x.TAXENTITYCODE,
                    Description = x.TAXENTITYDESCRIPTION,
                    CorporateDefault = x.DEFAULTFLAG
                }
                );
            foreach (var entity in enities)
            {
                var taxEntity = new TaxEntity();
                taxEntity.Id = entity.Id.ToInt();
                taxEntity.TaxEntityCode = entity.Code;
                taxEntity.TaxEntityDescription = entity.Description;
                taxEntity.CorporateDefault = entity.CorporateDefault == "Y";
                taxEntities.Add(taxEntity);
            }
            return taxEntities;
        }

        [Trace]
        private List<TaxEntityRate> QueryTaxEntityRates(int taxEntityId)
        {
            var taxEntityRates = new List<TaxEntityRate>();
            var entities = context.EMS_TAX_ENTITY_RATES.Where(x => x.TAXENTITYID == taxEntityId).Select(
                x => new
                {
                    taxDeductionAllowed = x.TAXDEDUCTIONALLOWED,
                    NOLPosition = x.NOLPOSITION,
                    asOfDate = x.ASOFDATE,
                    taxRate = x.EFFECTIVETAXRATE,
                    taxEntityId = x.TAXENTITYID
                });

            foreach (var entity in entities.ToList())
            {
                var taxEntityRate = new TaxEntityRate();
                taxEntityRate.AsOfDate = entity.asOfDate;
                taxEntityRate.TaxDeductionAllowed = entity.taxDeductionAllowed == "Y";
                taxEntityRate.NOLPosition = entity.NOLPosition == "Y";
                taxEntityRate.StatutoryTaxRate = entity.taxRate.Value;
                taxEntityRate.TaxEntityId = entity.taxEntityId.ToInt();
                taxEntityRates.Add(taxEntityRate);
            }
            return taxEntityRates;
        }

        #endregion

        [Trace]
        public AccountingOptions GetAccountingOptions(int companyId)
        {
            var accountingOptions = new AccountingOptions();
            var experienceGroupList = new List<Dictionary<int, string>>();
            var experienceGroupEntities =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 20);
            foreach (var experienceGroup in experienceGroupEntities.ToList())
            {
                var item = new Dictionary<int, string>
                {
                    {experienceGroup.LOOKUPID.ToInt(), experienceGroup.VALUE}

                };
                experienceGroupList.Add(item);
            }
            accountingOptions.ExperienceGroups = experienceGroupList;

            var vestingYearsList = new List<Dictionary<decimal, string>>();


            var vestingShedules = context.BS__EMS_VESTING_SCHEDULES.AsNoTracking()
                                                                   .Where(_ => _.COMPANYID == companyId
                                                                            && _.VESTINGYEARS != null)
                                                                   .GroupBy(_ => _.VESTINGYEARS)
                                                                   .Select(_ => _.Key.Value);

            var vestingTemplates = context.BS__EMS_VESTING_TEMPLATES.AsNoTracking()
                                                                    .Where(_ => _.COMPANYID == companyId
                                                                        && _.VESTINGYEARS != null)
                                                                    .GroupBy(_ => _.VESTINGYEARS)
                                                                    .Select(_ => _.Key.Value);


            var vestingYearEntities = vestingShedules.Union(vestingTemplates)
                                                     .OrderBy(_ => _);

            foreach (var vestingYear in vestingYearEntities)
            {
                var item = new Dictionary<decimal, string>
                    {
                        {vestingYear, vestingYear.ToString()}
                    };
                vestingYearsList.Add(item);
            }

            accountingOptions.VestingPeriods = vestingYearsList;

            var awardTypeList = new List<Dictionary<string, string>>();
            var awardListEntities = context.EMS_AWARD_TYPES.Distinct(x => x.SECONDARYCODE).Select(x => new
            {
                awardType = x.SECONDARYCODE,
                value = x.EMSAWARDTYPECODE
            });

            foreach (var awardType in awardListEntities)
            {
                var item = new Dictionary<string, string>
                {
                    {awardType.value, awardType.awardType}

                };
                awardTypeList.Add(item);
            }
            accountingOptions.AwardTypes = awardTypeList;

            var securities = new List<Dictionary<int, string>>();
            var entities = context.BS__EMS_SECURITIES.Where(x => x.COMPANYID == companyId).Select(x => new
            {
                securityID = x.SECURITYID,
                name = x.SECURITYNAME
            });
            foreach (var security in entities)
            {
                var item = new Dictionary<int, string>
                {
                    {security.securityID.ToInt(), security.name}

                };
                securities.Add(item);
            }
            accountingOptions.Securities = securities;

            var grantPackageCodes = new List<Dictionary<int, string>>();
            var grantPackageCodesList =
                context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 29) // look up category 29 is grant package code name
                    .Select(x => new
                    {
                        grantPackageCodeId = x.LOOKUPID,
                        grantPackageCode = x.VALUE
                    }).ToList();
            foreach (var grantPackageCode in grantPackageCodesList)
            {
                var item = new Dictionary<int, string>
                {
                    {
                        grantPackageCode.grantPackageCodeId.ToInt(),
                        grantPackageCode.grantPackageCode
                    }
                };
                grantPackageCodes.Add(item);
            }
            accountingOptions.GrantPackageCodes = grantPackageCodes;

            var expectedTermsList = new List<Dictionary<decimal, string>>();
            var expectedTerms = context.EMS_OPTION_EXPECTED_LIVES.Where(x => x.COMPANYID == companyId).Select(
                x => new
                {
                    key = x.EXPECTEDLIFE,
                    value = x.EXPECTEDLIFE
                }).Union(context.EMS_OPTION_EXPECTED_LIVES.Where(x => x.COMPANYID == companyId).
                    Join(context.BS__EMS_VESTING_TEMPLATES, el => el.COMPANYID, vt => vt.COMPANYID, (el, vt) => new
                    {
                        EMS_OPTION_EXPECTED_LIFE = el,
                        BS__EMS_VESTING_TEMPLATE = vt
                    }).Where(x => x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR != null && x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS != null).Select(
                        x => new
                        {
                            key = (x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR * x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS),
                            value = (x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR * x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS)
                        }
                    )
                ).Union(context.BS__EMS_VESTING_SCHEDULES.AsExpandable().Where(x => x.COMPANYID == companyId).Select(
                    x => new
                    {
                        key = x.VESTINGYEARS,
                        value = x.VESTINGYEARS
                    })
                ).Union(context.BS__EMS_VESTING_TEMPLATES.AsExpandable().Where(x => x.COMPANYID == companyId).Select(
                    x => new
                    {
                        key = x.VESTINGYEARS,
                        value = x.VESTINGYEARS
                    }
                )).OrderBy(x => x.value);
            foreach (var term in expectedTerms.ToList())
            {
                if (term.key != null)
                {
                    var item = new Dictionary<decimal, string>
                    {
                        {
                            term.key.ToDecimal(),
                            term.value.ToString()
                        }
                    };
                    expectedTermsList.Add(item);
                }
            }
            accountingOptions.ExpectedTerms = expectedTermsList;

            var stockExchangeOptionsList = new List<Dictionary<string, string>>();
            var exchanges =
                context.EMS_STOCK_EXCHANGES.Where(
                    x =>
                        context.BS__LOOKUP_VALUES.Where(y => y.LOOKUPCATEGORYID == 16 && y.COMPANYID == companyId)
                            .Select(y => y.VALUE)
                            .Union(
                                context.BS__EMS_SECURITIES.Where(z => z.COMPANYID == companyId)
                                    .Select(z => z.XIEXCHANGEID)).Contains(x.XIEXCHANGEID)
                                    ).Select(x => new
                                    {
                                        id = x.XIEXCHANGEID,
                                        value = x.NAME
                                    });

            foreach (var exchange in exchanges)
            {
                var item = new Dictionary<string, string>
                {
                    {
                        exchange.id,
                        exchange.value
                    }
                };
                stockExchangeOptionsList.Add(item);
            }
            accountingOptions.StockExchanges = stockExchangeOptionsList;

            accountingOptions.TickerStockExchanges = context.EMS_STOCK_EXCHANGES
                .Where(x => x.ISSUPPORTED == "Y")
                .OrderByDescending(x => x.USAEXCHANGEFLAG)
                .ThenBy(x => x.SORTORDER)
                .ThenBy(x => x.NAME)
                .Select(x => new { x.XIEXCHANGEID, x.NAME })
                .AsEnumerable()
                .Select(x => new Dictionary<string, string> { { x.XIEXCHANGEID, x.NAME } })
                .ToList();

            return accountingOptions;
        }

        [Trace]
        public Dictionary<decimal, string> GetPlansList(int companyId)
        {
            var entities = context.BS__EMS_STOCK_OPTION_PLANS.Join(context.BS__EMS_SECURITIES, op => op.SECURITYID,
                s => s.SECURITYID, (op, s) => new
                {
                    BS__EMS_STOCK_OPTION_PLAN = op,
                    BS__EMS_SECURITIES = s
                }).Where(x => x.BS__EMS_SECURITIES.COMPANYID == companyId).Select(
                    x => new
                    {
                        key = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANID,
                        value = x.BS__EMS_STOCK_OPTION_PLAN.STOCKOPTIONPLANNAME
                    });
            return entities.ToList().ToDictionary(entity => entity.key, entity => entity.value);
        }

        [Trace]
        public Dictionary<decimal, string> GetGrantPackageCodes(int companyId)
        {
            var entities = context.BS__LOOKUP_VALUES.Where(x => x.COMPANYID == companyId && x.LOOKUPCATEGORYID == 29)
                .Select(
                    x => new
                    {
                        key = x.LOOKUPCATEGORYID,
                        value = x.VALUE
                    }
                );
            return entities.ToList().ToDictionary(entity => entity.key, entity => entity.value);
        }

        [Trace]
        public Dictionary<string, decimal> GetAllPossibleExpectedLives(int companyId)
        {
            var entities = context.EMS_OPTION_EXPECTED_LIVES.Where(x => x.COMPANYID == companyId).Select(
                x => new
                {
                    key = x.EXPECTEDLIFE,
                    value = x.EXPECTEDLIFE
                }).Union(context.EMS_OPTION_EXPECTED_LIVES.Where(x => x.COMPANYID == companyId).
                    Join(context.BS__EMS_VESTING_TEMPLATES, el => el.COMPANYID, vt => vt.COMPANYID, (el, vt) => new
                    {
                        EMS_OPTION_EXPECTED_LIFE = el,
                        BS__EMS_VESTING_TEMPLATE = vt
                    }).Where(x => x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR != null && x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS != null).Select(
                        x => new
                        {
                            key = (x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR * x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS),
                            value = (x.EMS_OPTION_EXPECTED_LIFE.VESTINGYEARSFACTOR * x.BS__EMS_VESTING_TEMPLATE.VESTINGYEARS)
                        }
                    )
                ).Union(context.BS__EMS_VESTING_SCHEDULES.AsExpandable().Where(x => x.COMPANYID == companyId).Select(
                    x => new
                    {
                        key = x.VESTINGYEARS,
                        value = x.VESTINGYEARS
                    })
                ).Union(context.BS__EMS_VESTING_TEMPLATES.AsExpandable().Where(x => x.COMPANYID == companyId).Select(
                    x => new
                    {
                        key = x.VESTINGYEARS,
                        value = x.VESTINGYEARS
                    }
                )).OrderBy(x => x.value);

            return entities.ToList().ToDictionary(entity => entity.key.ToString(), entity => entity.value.ToDecimal());
        }

        #region Recharge Details
        /// <summary>
        /// Gets Exercise Market Values
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageNum"></param>
        /// <param name="filters"></param>
        /// <param name="sortColumn"></param>
        /// <param name="sortDescending"></param>
        /// <returns></returns>
        [Trace]
        public Tuple<int, List<ExerciseMarketValue>> GetExerciseMarketValues(int companyId, int pageSize, int pageNum, Dictionary<string, List<string>> filters, string sortColumn, bool sortDescending)
        {
            var exerciseMarketValues = new List<ExerciseMarketValue>();
            var count = 0;

            var entities = (from emv in context.EMS_RECHARGE_EXER_MARKET_VAL
                            join ar in context.EMS_RECHARGE_ALLOC_RULE on emv.COUNTRYCODE equals ar.COUNTRYCODE
                            join lv in context.BS__LOOKUP_VALUES on new { ar.COMPANYID, CC = ar.COUNTRYCODE, CID = (decimal?)companyId } equals new { lv.COMPANYID, CC = lv.VALUE, CID = lv.COMPANYID }
                            join lc in context.BS__LOOKUP_CATEGORIES on new { lv.LOOKUPCATEGORYID, CAT = "Countries" } equals new { lc.LOOKUPCATEGORYID, CAT = lc.LOOKUPCATEGORY }
                            select new
                            {
                                emv.EXERMKTVALUEID,
                                emv.COUNTRYCODE,
                                emv.EFFECTIVEDATE,
                                emv.EXERMARKETVALUE,
                                lv.DESCRIPTION
                            }).Sort(sortColumn.ToUpper(), sortDescending);

            if (filters != null && filters.Count > 0)
            {
                // country
                if (filters.ContainsKey("description"))
                {
                    var searchItem = filters["description"].FirstOrDefault();
                    entities = entities.Where(x => x.DESCRIPTION.ToUpper().Contains(searchItem.ToUpper()));

                }

                // effectiveDate 
                if (filters.ContainsKey("effectiveDate") && filters["effectiveDate"].Count == 2)
                {
                    var startDate = filters["effectiveDate"][0].ToDateTime();
                    var endDate = filters["effectiveDate"][1].ToDateTime();
                    entities = entities.Where(x => x.EFFECTIVEDATE >= startDate && x.EFFECTIVEDATE <= endDate);
                }

                // marketValue
                if (filters.ContainsKey("marketValueDisplay"))
                {
                    var searchItem = filters["marketValueDisplay"].FirstOrDefault();
                    decimal decimalSearchItem;
                    if (decimal.TryParse(searchItem, out decimalSearchItem))
                    {
                        entities = entities.Where(x => x.EXERMARKETVALUE == decimalSearchItem);
                    }

                }
            }

            count = entities.Count();

            var materializedEntities = entities.Skip(pageSize * (pageNum - 1)).Take(pageSize).ToList();
            materializedEntities.ForEach(v =>
            {
                var marketValue = new ExerciseMarketValue
                {
                    ExerciseMarketValueId = (int)v.EXERMKTVALUEID,
                    CountryCode = v.COUNTRYCODE,
                    EffectiveDate = v.EFFECTIVEDATE,
                    MarketValue = v.EXERMARKETVALUE,
                    Description = v.DESCRIPTION
                };
                exerciseMarketValues.Add(marketValue);
            });

            var tuple = Tuple.Create(count, exerciseMarketValues);
            return tuple;
        }

        /// <summary>
        /// Gets Exercise Market Value Countries List
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public Dictionary<string, string> GetEmvCountries(int companyId)
        {
            var result = (from ar in context.EMS_RECHARGE_ALLOC_RULE
                          join lv in context.BS__LOOKUP_VALUES on new
                          {
                              ar.COMPANYID,
                              CC = ar.COUNTRYCODE,
                              CID = ar.COMPANYID,
                              LCID = (decimal)6
                          }
                              equals new
                              {
                                  lv.COMPANYID,
                                  CC = lv.VALUE,
                                  CID = (decimal?)companyId,
                                  LCID = lv.LOOKUPCATEGORYID
                              }
                          select new
                          {
                              ar.COUNTRYCODE,
                              lv.DESCRIPTION
                          }).OrderBy(lv => lv.DESCRIPTION)
                .ToDictionary(ar => ar.COUNTRYCODE.ToUpper(), lv => lv.DESCRIPTION);

            return !result.Any() ? new Dictionary<string, string>() : result;
        }

        /// <summary>
        /// Gets all available legal entities
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public List<LegalEntity> GetAllLegalEntities(int companyId)
        {
            var result = new List<LegalEntity>();

            var badList = new List<decimal>();
            var badListQuery = context.EMS_RECHARGE_ENTITIES.Where(lid => lid.RECHARGEELIGIGLE == "Y").Select(lid => new { lid.LOOKUPID }).ToList();
            badListQuery.ForEach(t => badList.Add(t.LOOKUPID));

            var query = context.BS__LOOKUP_VALUES.Where(t => t.COMPANYID == companyId
                 && t.LOOKUPCATEGORYID == 4
                 && !String.IsNullOrEmpty(t.DESCRIPTION)
                 && !badList.Contains(t.LOOKUPID)
                 ).Select(t =>
                    new
                    {
                        t.LOOKUPID,
                        t.VALUE,
                        t.DESCRIPTION
                    }
            ).ToList();

            query.ForEach(t => result.Add(new LegalEntity
            {
                LookupId = (int)t.LOOKUPID,
                Description = $"{t.VALUE}-{t.DESCRIPTION}"
            }));

            return result;
        }

        /// <summary>
        /// Gets All Eligible Entitites
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public List<LegalEntity> GetEligibleLegalEntities(int companyId)
        {
            var result = new List<LegalEntity>();

            var query = context.EMS_RECHARGE_ENTITIES.Where(a => a.RECHARGEELIGIGLE == "Y" && a.BS__LOOKUP_VALUE.COMPANYID == companyId).Select(a => new
            {
                a.LOOKUPID,
                a.BS__LOOKUP_VALUE
            }).ToList();

            query.ForEach(a => result.Add(new LegalEntity
            {
                LookupId = (int)a.LOOKUPID,
                Description = $"{a.BS__LOOKUP_VALUE.VALUE}-{a.BS__LOOKUP_VALUE.DESCRIPTION}"
            }));

            return result;
        }

        /// <summary>
        /// Save a legal entity status 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveLegalEntity(LegalEntity entity)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("p_lookupid", OracleDbType.Int32).Value = entity.LookupId,
                new OracleParameter("p_rechargeeligigle", OracleDbType.Char).Value = entity.RechargeEligible ? "Y" : "N"
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_recharge.save_eligible_legal_entities(" +
                                                   "p_lookupid => :p_lookupid," +
                                                   "p_rechargeeligigle => :p_rechargeeligigle);" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving Legal Entity.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error saving Legal Entity.");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Gets Country Rule List
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public List<CountryRule> GetCountryRules(int companyId)
        {
            var rules = new List<CountryRule>();

            var values = (from t in context.EMS_RECHARGE_COUNTRY_RULE
                          join ar in context.EMS_RECHARGE_ALLOC_RULE on t.ALLOCID equals ar.ALLOCID
                          join lv in context.BS__LOOKUP_VALUES on new
                          {
                              CID = (decimal?)t.COMPANYID,
                              INCID = (decimal?)companyId,
                              CC = ar.COUNTRYCODE,
                              LCID = (decimal)6
                          } equals new
                          {
                              CID = lv.COMPANYID,
                              INCID = lv.COMPANYID,
                              CC = lv.VALUE,
                              LCID = lv.LOOKUPCATEGORYID
                          }
                          select new
                          {
                              lv.DESCRIPTION,
                              ar.COUNTRYCODE,
                              t.RULEID,
                              t.PRICEDATEBASIS,
                              t.ALLOCID
                          }).ToList();

            values.ForEach(v =>
            {
                var countryRule = new CountryRule
                {
                    Description = v.DESCRIPTION,
                    CountryCode = v.COUNTRYCODE,
                    Rule = $"Rule {v.RULEID}",
                    Basis = String.Equals(v.PRICEDATEBASIS, "E", StringComparison.OrdinalIgnoreCase)
                        ? "Exercise"
                        : "Vest",
                    AllocId = v.ALLOCID,
                    RuleId = v.RULEID
                };
                rules.Add(countryRule);
            });

            return rules.Where(r => !String.IsNullOrEmpty(r.Description)).OrderBy(r => r.Description).ToList();
        }

        /// <summary>
        /// Gets list of Taxation Rules
        /// </summary>
        /// <returns></returns>
        [Trace]
        public Dictionary<string, string> GetTaxationRules()
        {
            var result = (from tr in context.EMS_TAXABLE_GAIN_RULE
                          select new
                          {
                              tr.RULEID,
                              tr.DESCRIPTION,
                              tr.LASTMODDATETIME,
                              tr.LASTMODUSERID
                          }).OrderBy(t => t.RULEID)
                .ToDictionary(a => a.RULEID.ToString(CultureInfo.InvariantCulture), a => "Rule " + a.RULEID);

            return !result.Any() ? new Dictionary<string, string>() : result;
        }

        /// <summary>
        /// Delete the Exercise Market Value
        /// </summary>
        /// <param name="emvId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteExerciseMarketValue(int emvId)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("p_exermktvalueid", OracleDbType.Int32).Value = emvId
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_recharge.delete_exer_mkt_value(p_exermktvalueid => :p_exermktvalueid); " +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting Exercise Market Value.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error deleting Exercise Market Value.");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Save the Exercise Market Value 
        /// </summary>
        /// <param name="emv"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveExerciseMarketValue(ExerciseMarketValue emv, int companyId)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("p_exermktvalueid", OracleDbType.Int32).Value = emv.ExerciseMarketValueId,
                new OracleParameter("p_countrycode", OracleDbType.Varchar2).Value = emv.CountryCode,
                new OracleParameter("p_effectivedate", OracleDbType.Date).Value = emv.EffectiveDate,
                new OracleParameter("p_exermarketvalue", OracleDbType.Decimal).Value = emv.MarketValue,
                new OracleParameter("p_companyid", OracleDbType.Int32).Value = companyId
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_recharge.save_exer_mkt_value(" +
                                                   "p_exermktvalueid => :p_exermktvalueid," +
                                                   "p_countrycode => :p_countrycode," +
                                                   "p_effectivedate => :p_effectivedate," +
                                                   "p_exermarketvalue => :p_exermarketvalue," +
                                                   "p_companyid => :p_companyid);" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving Exercise Market Value.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error saving Exercise Market Value.");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Delete the Company Rule
        /// </summary>
        /// <param name="allocId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult DeleteCountryRule(int allocId)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("p_allocid", OracleDbType.Int32).Value = allocId
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_recharge.delete_company_taxation_rule(p_allocid => :p_allocid); " +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error deleting Company Rule.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error deleting Company Rule.");
                return result;
            }
            return result;
        }

        /// <summary>
        /// Save the Country Rule 
        /// </summary>
        /// <param name="rule"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        public ISaveResult SaveCountryRule(CountryRule rule, int companyId)
        {
            var result = new SaveResult();
            object[] parameters = {
                new OracleParameter("p_companyid", OracleDbType.Int32).Value = companyId,
                new OracleParameter("p_countrycode", OracleDbType.Varchar2).Value = rule.CountryCode,
                new OracleParameter("p_ruleid", OracleDbType.Int32).Value = rule.RuleId,
                new OracleParameter("p_basis", OracleDbType.Varchar2).Value = rule.Basis
            };

            try
            {
                context.Database.ExecuteSqlCommand("BEGIN " +
                                                   "pkg_ems_recharge.save_company_rules(" +
                                                   "p_companyid => :p_companyid," +
                                                   "p_countrycode => :p_countrycode," +
                                                   "p_ruleid => :p_ruleid," +
                                                   "p_basis => :p_basis);" +
                                                   "END;", parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error saving Country Rule.");
                var errorResult = new SaveResult();
                errorResult.Errors.Add("Error saving Country Rule.");
                return result;
            }
            return result;
        }



        #endregion

        #region Period End Close (Snapshot)
        [Trace]
        public List<PeriodEndClose> GetPeriodEndCloseList(int companyId, bool includeIsLive)
        {
            var lstEquityHolderAttributes = context.EMS_EQUITYHOLDER_ATTRIBUTE
                .Where(x => x.COMPANYID == companyId).ToList();

            if (includeIsLive)
            {
                return context.PEC_MASTERS.Where(x => x.COMPANYID == companyId).AsEnumerable()
                    .Select(x => FromDbToPeriodEndClose(x, lstEquityHolderAttributes)).ToList();
            }            

            return context.PEC_MASTERS.Where(x => x.COMPANYID == companyId && x.ISLIVE == "N").AsEnumerable()
                .Select(x => FromDbToPeriodEndClose(x, lstEquityHolderAttributes)).ToList();
        }

        [Trace]
        public PeriodEndClose GetPeriodEndCloseOrDefault(int id)
        {
            var x = context.PEC_MASTERS.FirstOrDefault(entity => entity.PECMASTERID == id);
            return x == null ? null : FromDbToPeriodEndClose(x);
        }

        public bool HasNextPeriodEndClose(int id, bool? active)
        {
            if(active is null)
                return context.PEC_MASTERS.Any(entity => entity.PRIORID == id);// active and inactive

            var strActive = active == true ? "Y" : "N";
            return context.PEC_MASTERS.Any(entity => entity.PRIORID == id && entity.ACTIVE == strActive);
        }

        public List<PeriodEndClose> GetPrevPeriodEndCloseList(int fiscalPeriodId, int companyId)
        {
            var fiscalPeriod = context.EMS_FISCAL_PERIOD.FirstOrDefault(x => x.FISCALPERIODID == fiscalPeriodId);

            if (fiscalPeriod == null)
                throw new Exception($"Fiscal Period {fiscalPeriodId} does not exist");

            var yearOfThePrevious = fiscalPeriod.FISCALPERIODSTART.GetValueOrDefault().AddMonths(-1).Year;

            var fiscalPeriods = context.EMS_FISCAL_PERIOD.Where(x => x.COMPANYID == companyId && x.MONTHQUARTERFLAG == fiscalPeriod.MONTHQUARTERFLAG);

            switch (new AccountingEnumTranslator().TranslateFiscalPeriodFrequency(fiscalPeriod.MONTHQUARTERFLAG))
            {
                case FiscalPeriodFrequency.Yearly:
                    fiscalPeriods = fiscalPeriods.Where(x => x.FISCALPERIODEND.Value.Year == fiscalPeriod.FISCALPERIODSTART.Value.Year - 1);
                    break;
                case FiscalPeriodFrequency.Quarterly:
                case FiscalPeriodFrequency.Monthly:
                    {
                        fiscalPeriods = fiscalPeriods.Where(x => x.FISCALPERIODEND.Value.Month == fiscalPeriod.FISCALPERIODSTART.Value.Month - 1
                                                 && x.FISCALPERIODEND.Value.Year == yearOfThePrevious);
                    }
                    break;
            }

            var prevFiscalPeriod = fiscalPeriods.AsExpandable().Select(
                 x => new
                 {
                     Id = x.FISCALPERIODID,
                     CompanyId = x.COMPANYID,
                     StartDate = x.FISCALPERIODSTART,
                     EndDate = x.FISCALPERIODEND,
                     Code = x.FISCALPERIODCODE,
                     Frequency = x.MONTHQUARTERFLAG
                 }
             ).ToList().OrderByDescending(x => x.EndDate).FirstOrDefault();

            //Search on PeriodEndClose table where uses the prevFiscalPeriod (Only Reported=YES can be used as Prev-PeriodEndClose)
            var prevPeriodEndCloses = context.PEC_MASTERS
                                                .Where(x => x.FISCALPERIODID == prevFiscalPeriod.Id && x.REPORTED == "Y")
                                                .AsEnumerable().Select(x => FromDbToPeriodEndClose(x)).ToList();

            return prevPeriodEndCloses;
        }

        public List<FiscalPeriod> GetNextFiscalPeriod(int periodEndCloseId, int companyId)
        {
            var periodEndClose = GetPeriodEndCloseOrDefault(periodEndCloseId);
            if (periodEndClose == null)
                throw new Exception($"Period End Close {periodEndCloseId} does not exist");

            var currentFiscalPeriod = context.EMS_FISCAL_PERIOD.FirstOrDefault(x => x.FISCALPERIODID == periodEndClose.FiscalPeriodId);
            if (currentFiscalPeriod == null)
                throw new Exception($"Fiscal Period {periodEndClose.FiscalPeriodId} does not exist");

            if (periodEndClose.LifeToDate)//If an LTD Prev SS is chosen, we display all monthly, quarterly, yearly FPs in the FP dropdown after the FP end date mentioned above.
            {
                return context.EMS_FISCAL_PERIOD.Where(x => x.COMPANYID == companyId && x.FISCALPERIODSTART > currentFiscalPeriod.FISCALPERIODEND).AsEnumerable()
                    .Select(x => new FiscalPeriod
                    {
                        Id = x.FISCALPERIODID.ToInt(),
                        CompanyId = x.COMPANYID.ToInt(),
                        StartDate = x.FISCALPERIODSTART ?? default,
                        EndDate = x.FISCALPERIODEND ?? default,
                        FiscalPeriodCode = x.FISCALPERIODCODE,
                        FiscalPeriodFrequency = new AccountingEnumTranslator().TranslateFiscalPeriodFrequency(x.MONTHQUARTERFLAG)
                    })
                    .OrderBy(x => x.StartDate.Year)
                    .ThenBy(x => x.FiscalPeriodFrequency)
                    .ThenBy(x => x.StartDate)
                    .ToList();
            }

            var yearOfTheNextFiscalPeriod = currentFiscalPeriod.FISCALPERIODEND.GetValueOrDefault().AddMonths(1).Year;

            var fiscalPeriods = context.EMS_FISCAL_PERIOD.Where(x => x.COMPANYID == companyId && x.MONTHQUARTERFLAG == currentFiscalPeriod.MONTHQUARTERFLAG);

            switch (new AccountingEnumTranslator().TranslateFiscalPeriodFrequency(currentFiscalPeriod.MONTHQUARTERFLAG))
            {
                case FiscalPeriodFrequency.Yearly:
                    fiscalPeriods = fiscalPeriods.Where(x => x.FISCALPERIODSTART.Value.Year == currentFiscalPeriod.FISCALPERIODEND.Value.Year + 1);
                    break;
                case FiscalPeriodFrequency.Quarterly:
                case FiscalPeriodFrequency.Monthly:
                    {
                        var nextMonth = currentFiscalPeriod.FISCALPERIODEND.GetValueOrDefault().AddMonths(1);
                        fiscalPeriods = fiscalPeriods.Where(x => x.FISCALPERIODSTART.Value.Month == nextMonth.Month
                                                                 && x.FISCALPERIODEND.Value.Year == yearOfTheNextFiscalPeriod);
                    }
                    break;
            }

            var nextFiscalPeriod = fiscalPeriods.ToList().OrderByDescending(x => x.FISCALPERIODSTART).FirstOrDefault();
            if (nextFiscalPeriod == null)
                return new List<FiscalPeriod>();

            return new List<FiscalPeriod>
            {
                new FiscalPeriod
                {
                    Id = nextFiscalPeriod.FISCALPERIODID.ToInt(),
                    CompanyId = nextFiscalPeriod.COMPANYID.ToInt(),
                    StartDate = nextFiscalPeriod.FISCALPERIODSTART ?? default,
                    EndDate = nextFiscalPeriod.FISCALPERIODEND ?? default,
                    FiscalPeriodCode = nextFiscalPeriod.FISCALPERIODCODE,
                    FiscalPeriodFrequency = new AccountingEnumTranslator().TranslateFiscalPeriodFrequency(nextFiscalPeriod.MONTHQUARTERFLAG)
                }
            };
        }

        private static PeriodEndClose FromDbToPeriodEndClose(PEC_MASTER dbPecMaster, List<EMS_EQUITYHOLDER_ATTRIBUTE> equityholderAtribute = null)
        {
            return new PeriodEndClose
            {
                Id = dbPecMaster.PECMASTERID,
                LockDownId = dbPecMaster.LockdownMaster.LOCKDOWNID,
                LockDownName = dbPecMaster.LockdownMaster.NAME,
                FiscalPeriodId = dbPecMaster.FISCALPERIODID,
                CompanyId = dbPecMaster.COMPANYID,
                PredecessorId = dbPecMaster.PRIORID,
                PredecessorName = dbPecMaster.Prior == null ? "" : dbPecMaster.Prior.NAME,
                StartDate = dbPecMaster.STARTTIME,
                EndDate = dbPecMaster.ENDTIME,
                Name = dbPecMaster.NAME,
                AccountingStandard = dbPecMaster.ACCOUNTINGSTANDARD,
                CreatedBy = dbPecMaster.LastModUser.LOGINID,
                Active = dbPecMaster.ACTIVE == "Y",
                FutureProjection = dbPecMaster.FUTUREPROJECTION == "Y",
                Reported = dbPecMaster.REPORTED == "Y",
                RunTimeStart = dbPecMaster.RUNTIMESTART,
                RunTimeEnd = dbPecMaster.RUNTIMEEND,
                LifeToDate = dbPecMaster.LIFETODATE == "Y",
                Status = dbPecMaster.STATUS,
                IsLive = dbPecMaster.ISLIVE == "Y",
                NumberOfFutureProjections = dbPecMaster.NUMBEROFFUTUREPROJECTIONS,
                ParticipantAttributeId = dbPecMaster.PARTICIPANTATTRIBUTEID,
                ParticipantAttribute = equityholderAtribute?.Where(c => c.ID == dbPecMaster.PARTICIPANTATTRIBUTEID)
                    .Select(c => c.ATTRIBUTENAME).FirstOrDefault() ?? string.Empty
            };
        }

        public ISaveResult CreatePeriodEndClose(PeriodEndClose periodEndClose)
        {
            var user = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == periodEndClose.CreatedBy);
            if (user is null)
                throw new Exception($"User {periodEndClose.CreatedBy} does not exist");
            
            var pec = new PEC_MASTER()
            {
                LOCKDOWNID = periodEndClose.LockDownId,
                FISCALPERIODID = periodEndClose.FiscalPeriodId,
                COMPANYID = periodEndClose.CompanyId,
                NAME = periodEndClose.Name,
                PRIORID = periodEndClose.PredecessorId,
                STARTTIME = periodEndClose.StartDate,
                ENDTIME = periodEndClose.EndDate,
                RUNTIMESTART = DateTime.Now,
                //RUNTIMEEND = DateTime.Now,
                ACTIVE = periodEndClose.Active == true ? "Y" : "N",
                FUTUREPROJECTION = periodEndClose.FutureProjection == true ? "Y" : "N",
                REPORTED = periodEndClose.Reported == true ? "Y" : "N",
                LIFETODATE = periodEndClose.LifeToDate == true ? "Y" : "N",
                ACCOUNTINGSTANDARD = periodEndClose.AccountingStandard,
                LASTMODUSERID = user.USERID,
                STATUS = "READY TO START",
                ISLIVE = periodEndClose.IsLive == true ? "Y" : "N",
                NUMBEROFFUTUREPROJECTIONS = periodEndClose.NumberOfFutureProjections,
                PARTICIPANTATTRIBUTEID = periodEndClose.ParticipantAttributeId,
            };

            context.PEC_MASTERS.Add(pec);

            var result = new SaveResult();
            result.RecordsChanged += context.SaveChanges();
            result.CreatedIds.Add(pec.PECMASTERID);
            periodEndClose.Id = pec.PECMASTERID;

            //Fire and forget the job sp
            Log.Information("Enqueueing Period End Close Job for company {CompanyId} Between {ReportBeginDate} and {ReportEndDate} for id {PecMasterId}",
                pec.COMPANYID, pec.STARTTIME, pec.ENDTIME, pec.PECMASTERID);

            BackgroundJob.Enqueue<IPeriodEndCloseBackgroundJobs>(
                x => x.RunPeriodEndCloseJob(pec.PECMASTERID, !periodEndClose.IsNewLockdown));

            return result;
        }

        public ISaveResult UpdatePeriodEndClose(PeriodEndClose periodEndClose)
        {
            var dbPec = context.PEC_MASTERS.FirstOrDefault(x => x.PECMASTERID == periodEndClose.Id);
            if (dbPec != null)
            {
                //Only update some props
                dbPec.ACTIVE = periodEndClose.Active == true ? "Y" : "N";
                dbPec.REPORTED = periodEndClose.Reported == true ? "Y" : "N";

                dbPec.PRIORID = periodEndClose.PredecessorId;

                context.Entry(dbPec).State = EntityState.Modified;

                var result = new SaveResult();
                result.RecordsChanged += context.SaveChanges();
                result.CreatedIds.Add(dbPec.PECMASTERID);
                return result;
            }

            throw new Exception("PEC_MASTER record not found.");
        }

        public ISaveResult RemovePeriodEndClose(PeriodEndClose periodEndClose)
        {
            var parameter = new OracleParameter("P_PECMASTERID", OracleDbType.Int32)
            {
                Value = periodEndClose.Id
            };

            var rowsAffected = context.Database.ExecuteSqlCommand("BEGIN SP_DELETE_PEC_FROM_ALL_TABLES(:P_PECMASTERID); END;", parameter);

            return new SaveResult
            {
                RecordsChanged = rowsAffected
            };
        }

        public ISaveResult RemovePeriodEndCloseFromTransactionUsedTables(PeriodEndClose periodEndClose)
        {
            var parameter = new OracleParameter("P_PECMASTERID", OracleDbType.Int32)
            {
                Value = periodEndClose.Id
            };

            var rowsAffected = context.Database.ExecuteSqlCommand("BEGIN SP_DELETE_PEC_FROM_TRANSACTIONS_USED(:P_PECMASTERID); END;", parameter);

            return new SaveResult
            {
                RecordsChanged = rowsAffected
            };
        }

        [Trace]
        public int? GetParticipantAttributeId(int companyId)
        {
            return context?.BS__EMS_COMPANIES?.Where(x => x.COMPANYID == companyId)?.Select(x => x.PARTICIPANTATTRIBUTEID)?.FirstOrDefault()?.ToInt();            
        }        

        #endregion

        #region LOCKDOWN

        public List<LockDown> GetLockDownList(int periodEndCloseId, int companyId)
        {
            var query = context.LOCKDOWN_MASTERS.Where(x => x.COMPANYID == companyId);

            var periodEndClose = context.PEC_MASTERS.FirstOrDefault(x => x.PECMASTERID == periodEndCloseId);
            if (periodEndClose != null)
            {
                query = query.Where(x => x.ASOFDATE >= periodEndClose.LockdownMaster.ASOFDATE);
            }

            // return Lockdowns with AsofDate >= than the selected PERIOD END CLOSE's Lockdown
            return query.ToList()
                .Select(x => new LockDown
                {
                    Id = x.LOCKDOWNID,
                    AsOfDate = x.ASOFDATE,
                    Name = x.NAME,
                    CompanyId = x.COMPANYID,
                    CreatedBy = x.CREATEDBYUSER.LOGINID
                }).ToList();
        }

        public List<LockDown> GetLockDownList(int companyId)
        {
            var dbLockdowns = context.LOCKDOWN_MASTERS.Where(x => x.COMPANYID == companyId)
                .Include(x => x.CREATEDBYUSER)
                .Include("CREATEDBYUSER.BS__EMS_CONTACT_INFO").ToList();

            var results = new List<LockDown>();
            foreach (var x in dbLockdowns)
            {
                var name = x.CREATEDBYUSER.LOGINID;
                if (x.CREATEDBYUSER.BS__EMS_CONTACT_INFO != null)
                {
                    name = $"{x.CREATEDBYUSER.BS__EMS_CONTACT_INFO.FIRSTNAME} {x.CREATEDBYUSER.BS__EMS_CONTACT_INFO.LASTNAME}";
                }

                results.Add(new LockDown
                {
                    Id = x.LOCKDOWNID,
                    AsOfDate = x.ASOFDATE,
                    Name = x.NAME,
                    CompanyId = x.COMPANYID,
                    CreatedBy = name
                });
            }
            return results;
        }

        public bool ExistsLockDownName(string name)
        {
            var dbLockdown = context.LOCKDOWN_MASTERS.FirstOrDefault(x => x.NAME == name);
            if (dbLockdown is null)
                return false;
            return true;
        }

        public ISaveResult CreateLockdown(LockDown lockdown)
        {
            var user = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == lockdown.CreatedBy);
            if (user is null)
                throw new Exception($"User {lockdown.CreatedBy} does not exist");

            var dbLockdown = new LOCKDOWN_MASTER
            {
                ASOFDATE = lockdown.AsOfDate,
                NAME = lockdown.Name,
                COMPANYID = lockdown.CompanyId,
                CREATEDBYUSER = user,
                CREATEDBYUSERID = user.USERID,
                CREATEDDATETIME = DateTime.Now
            };

            context.LOCKDOWN_MASTERS.Add(dbLockdown);

            var result = new SaveResult();
            result.RecordsChanged += context.SaveChanges();
            result.CreatedIds.Add(dbLockdown.LOCKDOWNID);
            lockdown.Id = dbLockdown.LOCKDOWNID;
            return result;
        }


        public ISaveResult DeleteLockDown(int id)
        {
            var result = new SaveResult();

            var entity = context.LOCKDOWN_MASTERS.FirstOrDefault(x => x.LOCKDOWNID == id);
            if (entity is null)
                return result;

            var referencedPec = context.PEC_MASTERS.FirstOrDefault(x => x.LOCKDOWNID == id);
            if (referencedPec != null) // Lockdowns used for a period end close record cannot be deleted.
            {
                var errorResult = new ErrorResult();
                errorResult.Errors.Add("Cannot delete Lockdown. It is used in a Period End Close.");
                return errorResult;
            }

            var eighteenMonthsAgo = DateTime.Now.AddMonths(-18);
            if (entity.CREATEDDATETIME < eighteenMonthsAgo)// Only delete if the Lockdown is more than 18 months old.
            {
                context.LOCKDOWN_MASTERS.Remove(entity);
                result.RecordsChanged += context.SaveChanges();
                return result;
            }
            else
            {
                // The date is within the last 18 months.
                var errorResult = new ErrorResult();
                errorResult.Errors.Add("Cannot delete Lockdown. Lockdown is less than 18 months old.");
                return errorResult;
            }
        }

        #endregion

    }
}