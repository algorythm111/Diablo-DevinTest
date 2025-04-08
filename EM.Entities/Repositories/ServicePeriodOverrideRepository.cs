using Datadog.Trace.Annotations;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Awards;
using EM.Entities.Results;
using EM.Utilities.Extensions;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using EM.Entities.Helpers;
using EM.BusinessLogic.Awards.Helpers;
using EM.Entities.Plans;
using System.Linq.Expressions;
using Oracle.ManagedDataAccess.Client;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with Service period overrides bulk Updates DB operations
    /// </summary>
    public class ServicePeriodOverrideRepository : SessionInfoRepository, IServicePeriodOverrideRepository
    {
        private const string AWARDTYPE_OPTION = "O";
        private const string AWARDTYPE_RESTRICTION = "R";
        private const string InvalidServicePeriodOverrides = "Invalid  Service Period Overrides";
        private readonly IFeatureRepository _featureRepository;

        public ServicePeriodOverrideRepository(IOracleContext databaseContext, IFeatureRepository featureRepository) : base(databaseContext)
        {
            _featureRepository = featureRepository;
        }

        ///<inheritdoc cref="IServicePeriodOverrideRepository.CreateServiceOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, long userId, long companyId)
        {

            if (servicePeriodOverride == null) return ResultErrorFactory.GetErrorResult(InvalidServicePeriodOverrides);

            var optionIds = servicePeriodOverride.Where(sp => sp.OptionId != null).Select(sp => sp.OptionId);
            var awardIds = servicePeriodOverride.Where(sp => sp.AwardId != null).Select(sp => sp.AwardId);
            var asOfDates = servicePeriodOverride.Select(sp => sp.AsOfDate);
            var vestingDates = servicePeriodOverride.Select(sp => sp.VestingDate);
            var grantIds = optionIds.Concat(awardIds);

            var options = await context.BS__EMS_OPTION_GRANTS.Where(g => optionIds.Contains((long)g.GRANTID) && g.COMPANYID == companyId).ToListAsync();
            var awards = await context.EMS_RS_AWARDS.Where(g => awardIds.Contains((long)g.RSAWARDID) && g.COMPANYID == companyId).ToListAsync();
            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            var predicate = PredicateBuilder.True<EMS_SERVICE_PERIOD_OVERRIDE>();
            predicate = predicate.And(servicePeriodOverrides => grantIds.Contains((long)servicePeriodOverrides.AWARDID) && asOfDates.Contains(servicePeriodOverrides.ASOFDATE));
            if(isPerformanceHybridModelFeatureEnabled)
            {
                predicate = predicate.And(servicePeriodOverrides => vestingDates.Contains(servicePeriodOverrides.VestingDate));
            }

            var existingServicePeriodOverrides = await context.EMS_SERVICE_PERIOD_OVERRIDES
                .AsExpandable()
                .Where(predicate)
                .ToListAsync();

            foreach (var sp in servicePeriodOverride)
            {
                var grantId = (sp.AwardId ?? sp.OptionId);
                var awardType = sp.AwardId != null ? AWARDTYPE_RESTRICTION : AWARDTYPE_OPTION;
                var equityHolderId = awardType == AWARDTYPE_OPTION ? options.FirstOrDefault(g => g.GRANTID == grantId)?.EQUITYHOLDERID : awards.FirstOrDefault(g => g.RSAWARDID == grantId)?.EQUITYHOLDERID;

                if (equityHolderId != null)
                {
                    var servicePeriod = existingServicePeriodOverrides.FirstOrDefault(s =>
                        s.AWARDID == grantId &&
                        s.ASOFDATE == sp.AsOfDate &&
                        s.AWARDTYPE == awardType &&
                        s.EQUITYHOLDERID == equityHolderId &&
                        (!isPerformanceHybridModelFeatureEnabled || s.VestingDate == sp.VestingDate));

                    await ProcessServicePeriodOverride(equityHolderId, grantId, awardType, sp, servicePeriod, userId, companyId);

                }
            }

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;

        }

        ///<inheritdoc cref="IServicePeriodOverrideRepository.UpdateServiceOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateServiceOverridesAsync(IList<ServicePeriodUpdate> servicePeriodOverride, long userId, long companyId)
        {
            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            if (servicePeriodOverride == null) return ResultErrorFactory.GetErrorResult(InvalidServicePeriodOverrides);

            var overrideIds = servicePeriodOverride.Select(s => s.OverrideId);

            var servicePeriodEntities = await context.EMS_SERVICE_PERIOD_OVERRIDES
                .Where(s => overrideIds.Contains((long)s.SERVICEPERIODOVERRIDEID))
                .ToListAsync();

            var updatedEntities = servicePeriodEntities
                .Select(servicePeriod =>
                {
                    var sp = servicePeriodOverride.FirstOrDefault(s =>
                        s.OverrideId == servicePeriod.SERVICEPERIODOVERRIDEID &&
                        (!isPerformanceHybridModelFeatureEnabled || s.VestingDate == servicePeriod.VestingDate));

                    if (sp == null)
                        return null;

                    bool recognizeUnamortized = sp.UnamortizedExpense?.ToUpper().Equals("Y") == true;

                    servicePeriod.SERVICEPERIODBEGINDATE = !isPerformanceHybridModelFeatureEnabled && recognizeUnamortized ?
                                                            GetServicePeriodOverrideBeginDate((int)servicePeriod.AWARDID, servicePeriod.AWARDTYPE, servicePeriod.ASOFDATE, (DateTime)sp.EndDate) : null;
                    servicePeriod.SERVICEPERIODENDDATE = sp.EndDate;
                    servicePeriod.LASTMODDATETIME = DateTime.Now;
                    servicePeriod.LASTMODUSERID = userId;
                    servicePeriod.RECOGNIZEUNAMTEXP = !isPerformanceHybridModelFeatureEnabled ? sp.UnamortizedExpense : null;
                    servicePeriod.ASOFDATE = (DateTime)sp.AsOfDate;

                    if (isPerformanceHybridModelFeatureEnabled)
                    {
                        servicePeriod.VestingDate = sp.VestingDate;
                    }

                    return servicePeriod;
                })
                .Where(e => e != null)
                .ToList(); // optional if you want to force execution or reuse updatedEntities

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        /// <summary>
        /// Get the begin date of a service period override
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="awardType"></param>
        /// <param name="asOfDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [Trace]
        private DateTime? GetServicePeriodOverrideBeginDate(int grantId, string awardType,
            DateTime? asOfDate, DateTime endDate)
        {
            if (!asOfDate.HasValue) { return null; }

            const string asOfDateParameter = "SPOASOFDATE";
            const string awardTypeParameter = "AWARDTYPE";
            const string endDateParameter = "SPOENDDATE";
            const string grantIdParameter = "GRANTID";

            var commandText = $"SELECT F_GET_SPO_BEGINDATE(:{grantIdParameter}, :{awardTypeParameter}, " +
                              $":{asOfDateParameter}, :{endDateParameter}) FROM DUAL";

            var queryResult = context.Database.SqlQuery<DateTime>(commandText,
                new[]
                {
                    new OracleParameter(grantIdParameter, grantId),
                    new OracleParameter(awardTypeParameter, awardType),
                    new OracleParameter(asOfDateParameter, asOfDate.Value),
                    new OracleParameter(endDateParameter, endDate)
                });

            return queryResult.Any() ? queryResult.First() : (DateTime?)null;
        }

        /// <summary>
        /// Helper method that Add(s) or update(s) service period override
        /// </summary>
        /// <param name="equityHolderId"></param>
        /// <param name="grantId"></param>
        /// <param name="awardType"></param>
        /// <param name="sp"></param>
        /// <param name="servicePeriod"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private async Task ProcessServicePeriodOverride(decimal? equityHolderId, long? grantId, string awardType, ServicePeriod sp, EMS_SERVICE_PERIOD_OVERRIDE servicePeriod, long userId, long companyId)
        {
            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            if (servicePeriod == null)
            {
                var overrideId = (await context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_SVC_PERIOD_OVERRIDE.NEXTVAL FROM DUAL").FirstOrDefaultAsync()).ToInt();
                EMS_SERVICE_PERIOD_OVERRIDE entity = new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = overrideId,
                    EQUITYHOLDERID = equityHolderId,
                    AWARDID = grantId,
                    AWARDTYPE = awardType,
                    SERVICEPERIODBEGINDATE = !isPerformanceHybridModelFeatureEnabled && sp.UnamortizedExpense?.ToUpper().Equals("Y") == true ?
                                                            GetServicePeriodOverrideBeginDate((int)sp.AwardId, sp.AwardType, sp.AsOfDate, (DateTime)sp.EndDate) : sp.BeginDate,
                    SERVICEPERIODENDDATE = sp.EndDate,
                    LASTMODDATETIME = System.DateTime.Now,
                    LASTMODUSERID = userId,
                    SOURCE_FLAG = "O",
                    ASOFDATE = sp.AsOfDate ?? System.DateTime.Now.Date,
                    RECOGNIZEUNAMTEXP = !isPerformanceHybridModelFeatureEnabled ? sp.UnamortizedExpense : null,
                };
                if (isPerformanceHybridModelFeatureEnabled)
                    entity.VestingDate = sp.VestingDate;

                context.EMS_SERVICE_PERIOD_OVERRIDES.Add(entity);
            }
            else
            {
                servicePeriod.SERVICEPERIODBEGINDATE = !isPerformanceHybridModelFeatureEnabled && sp.UnamortizedExpense?.ToUpper().Equals("Y") == true ?
                                                            GetServicePeriodOverrideBeginDate((int)servicePeriod.AWARDID, servicePeriod.AWARDTYPE, servicePeriod.ASOFDATE, (DateTime)sp.EndDate) : sp.BeginDate;
                servicePeriod.SERVICEPERIODENDDATE = sp.EndDate;
                servicePeriod.LASTMODDATETIME = System.DateTime.Now;
                servicePeriod.LASTMODUSERID = userId;  
                servicePeriod.RECOGNIZEUNAMTEXP = !isPerformanceHybridModelFeatureEnabled ? sp.UnamortizedExpense : null;
                if (isPerformanceHybridModelFeatureEnabled)
                    servicePeriod.VestingDate = sp.VestingDate;
            }
        }

        /// <inheritdoc cref="IServicePeriodOverrideRepository.GetServicePeriodOverridesAsync"/>
        [Trace]
        public async Task<IList<ServicePeriodGet>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var awardTranslator = new AwardEnumTranslator();
            var awardOptionFactory = new AwardOptionFactory();

            var isPerformanceHybridModelFeatureEnabled = _featureRepository
                .IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            var optionEntities = await GetOptionEntitiesAsync(companyId, optionIds, isPerformanceHybridModelFeatureEnabled);
            var awardEntities = await GetAwardEntitiesAsync(companyId, awardIds, isPerformanceHybridModelFeatureEnabled);

            optionEntities.AddRange(awardEntities);

            var servicePeriodOverrides = optionEntities
                .OrderBy(x => x.GrantNumber)
                .ThenBy(x => x.AsOfDate)
                .ToList();

            return servicePeriodOverrides.Select(servicePeriodOverride =>
            {
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType((int)servicePeriodOverride.PerformanceAwardTypeId);
                var awardType = awardTranslator.TranslateBankingToHybridAwardType(
                             awardOptionFactory.Construct(awardTranslator.TranslateAwardType(servicePeriodOverride.AwardType),
                                                    perfAwardType,
                                                    servicePeriodOverride.IsAutogenerated).AwardType,
                    servicePeriodOverride.IsHybridModel, isPerformanceHybridModelFeatureEnabled);

                servicePeriodOverride.VestingDate = isPerformanceHybridModelFeatureEnabled ? servicePeriodOverride.VestingDate : null;
                servicePeriodOverride.PerformanceCycle = awardType.IsPerformanceHybridGrant() ? servicePeriodOverride.PerformanceCycle : null;
                servicePeriodOverride.MetricName = awardType.IsPerformanceHybridGrant() ? servicePeriodOverride.MetricName : null;
                servicePeriodOverride.MetricNumber = awardType.IsPerformanceHybridGrant() ? servicePeriodOverride.MetricNumber : null;

                return servicePeriodOverride;
            }).ToList();

        }

        /// <summary>
        /// Gets the option entities for service period overrides
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="optionIds"></param>
        /// <param name="isPerformanceHybridModelFeatureEnabled"></param>
        /// <returns></returns>
        [Trace]
        private async Task<List<ServicePeriodGet>> GetOptionEntitiesAsync(long companyId, long[] optionIds, bool isPerformanceHybridModelFeatureEnabled) {
            return await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                 .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES.Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_OPTION)), Option => Option.GRANTID, Override => Override.AWARDID,
                    (Option, Override) => new { Option, Override }
                )
                .Select(servicePeriod => new ServicePeriodGet
                {
                    OptionId = (long)servicePeriod.Option.GRANTID,
                    OverrideId = (long)servicePeriod.Override.SERVICEPERIODOVERRIDEID,
                    FirstName = servicePeriod.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = servicePeriod.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = servicePeriod.Option.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = servicePeriod.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = servicePeriod.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = servicePeriod.Option.GRANTNUMBER,
                    AsOfDate = servicePeriod.Override.ASOFDATE,
                    BeginDate = servicePeriod.Override.SERVICEPERIODBEGINDATE,
                    EndDate = servicePeriod.Override.SERVICEPERIODENDDATE,
                    UnamortizedExpense = !isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.RECOGNIZEUNAMTEXP : null,
                    VestingDate = isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.VestingDate : null,
                    PerformanceAwardTypeId = 0,
                    AwardType = servicePeriod.Option.OPTIONTYPECODE,
                    IsPerformanceHybridModel = isPerformanceHybridModelFeatureEnabled
                })
                .ToListAsync();
        }

        /// <summary>
        /// Gets the award entities for service period overrides
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="awardIds"></param>
        /// <param name="isPerformanceHybridModelFeatureEnabled"></param>
        /// <returns></returns>
        [Trace]
        private async Task<List<ServicePeriodGet>> GetAwardEntitiesAsync(long companyId, long[] awardIds, bool isPerformanceHybridModelFeatureEnabled)
        {
            return await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                 .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                 .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES.Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_RESTRICTION)), Award => Award.RSAWARDID, Override => Override.AWARDID,
                    (Award, Override) => new { Award, Override }
                )
                .Select(servicePeriod => new ServicePeriodGet
                {
                    AwardId = (long)servicePeriod.Award.RSAWARDID,
                    OverrideId = (long)servicePeriod.Override.SERVICEPERIODOVERRIDEID,
                    FirstName = servicePeriod.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = servicePeriod.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = servicePeriod.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = servicePeriod.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = servicePeriod.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = servicePeriod.Award.AWARDNUMBER,
                    AsOfDate = servicePeriod.Override.ASOFDATE,
                    BeginDate = servicePeriod.Override.SERVICEPERIODBEGINDATE,
                    EndDate = servicePeriod.Override.SERVICEPERIODENDDATE,
                    UnamortizedExpense = !isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.RECOGNIZEUNAMTEXP : null,
                    VestingDate = isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.VestingDate : null,
                    PerformanceCycle = servicePeriod.Override.EMS_PERF_SCHEDULE.SCHEDULENAME,
                    MetricName = servicePeriod.Override.EMS_PERF_SEGMENT_METRIC.METRICNAME,
                    MetricNumber = (short?)servicePeriod.Override.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID,
                    PerformanceAwardTypeId = (int)servicePeriod.Award.PERFAWARDTYPEID,
                    IsPerformanceHybridModel = isPerformanceHybridModelFeatureEnabled,
                    AwardType = servicePeriod.Award.RESTRICTEDSTOCKTYPECODE,
                    IsAutogenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == servicePeriod.Award.PERFSCHEDULEID).Max(y => y.AUTOGENERATED).ToUpper().Equals("Y"),
                    IsHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == servicePeriod.Award.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL).ToUpper().Equals("Y"),
                }).ToListAsync();

        }

        /// <inheritdoc cref="IServicePeriodOverrideRepository.DeleteServicePeriodOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteServicePeriodOverridesAsync(long[] overrideIds, long companyId)
        {
            var servicePeriodOverridesToDelete = await context.EMS_SERVICE_PERIOD_OVERRIDES
                .AsExpandable()
                .Where(x => overrideIds.Contains((long)x.SERVICEPERIODOVERRIDEID) && x.EMS_EQUITYHOLDER.COMPANYID == companyId).ToListAsync();

            context.EMS_SERVICE_PERIOD_OVERRIDES.RemoveRange(servicePeriodOverridesToDelete);

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }
    }
}
