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
        public async Task<ISaveResult> CreateServiceOverridesAsync(IList<ServicePeriod> servicePeriodOverride, int userId, int companyId)
        {

            if (servicePeriodOverride == null) return ResultErrorFactory.GetErrorResult(InvalidServicePeriodOverrides);

            var optionIds = servicePeriodOverride.Where(sp => sp.OptionId != null).Select(sp => sp.OptionId);
            var awardIds = servicePeriodOverride.Where(sp => sp.AwardId != null).Select(sp => sp.AwardId);
            var asOfDates = servicePeriodOverride.Select(sp => sp.AsOfDate);
            var grantIds = optionIds.Concat(awardIds);

            var options = await context.BS__EMS_OPTION_GRANTS.Where(g => optionIds.Contains((long)g.GRANTID) && g.COMPANYID == companyId).ToListAsync();
            var awards = await context.EMS_RS_AWARDS.Where(g => awardIds.Contains((long)g.RSAWARDID) && g.COMPANYID == companyId).ToListAsync();

            var existingServicePeriodOverrides = await context.EMS_SERVICE_PERIOD_OVERRIDES.Where(s => grantIds.Contains((long)s.AWARDID)
                                                                                        && asOfDates.Contains(s.ASOFDATE)).ToListAsync();

            foreach (var sp in servicePeriodOverride)
            {
                var grantId = (sp.AwardId ?? sp.OptionId);
                var awardType = sp.AwardId != null ? AWARDTYPE_RESTRICTION : AWARDTYPE_OPTION;
                var equityHolderId = awardType == AWARDTYPE_OPTION ? options.FirstOrDefault(g => g.GRANTID == grantId)?.EQUITYHOLDERID : awards.FirstOrDefault(g => g.RSAWARDID == grantId)?.EQUITYHOLDERID;


                if (equityHolderId != null)
                {

                    var servicePeriod = existingServicePeriodOverrides.FirstOrDefault(s => s.AWARDID == grantId
                                                                                    && s.ASOFDATE == sp.AsOfDate
                                                                                    && s.AWARDTYPE == awardType
                                                                                    && s.EQUITYHOLDERID == equityHolderId);
                    await ProcessServicePeriodOverride(equityHolderId, grantId, awardType, sp, servicePeriod, userId);

                }
            }

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;

        }

        [Trace]
        private async Task ProcessServicePeriodOverride(decimal? equityHolderId, long? grantId, string awardType, ServicePeriod sp, EMS_SERVICE_PERIOD_OVERRIDE servicePeriod, int userId)
        {
            if (servicePeriod == null)
            {
                var overrideId = (await context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_SVC_PERIOD_OVERRIDE.NEXTVAL FROM DUAL").FirstOrDefaultAsync()).ToInt();
                EMS_SERVICE_PERIOD_OVERRIDE entity = new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = overrideId,
                    EQUITYHOLDERID = equityHolderId,
                    AWARDID = grantId,
                    AWARDTYPE = awardType,
                    SERVICEPERIODBEGINDATE = sp.BeginDate,
                    SERVICEPERIODENDDATE = sp.EndDate,
                    LASTMODDATETIME = System.DateTime.Now,
                    LASTMODUSERID = userId,
                    SOURCE_FLAG = "O",
                    ASOFDATE = sp.AsOfDate ?? System.DateTime.Now.Date,
                    RECOGNIZEUNAMTEXP = sp.UnamortizedExpense
                };
                context.EMS_SERVICE_PERIOD_OVERRIDES.Add(entity);
            }
            else
            {
                servicePeriod.SERVICEPERIODBEGINDATE = sp.BeginDate;
                servicePeriod.SERVICEPERIODENDDATE = sp.EndDate;
                servicePeriod.LASTMODDATETIME = System.DateTime.Now;
                servicePeriod.LASTMODUSERID = userId;
                servicePeriod.RECOGNIZEUNAMTEXP = sp.UnamortizedExpense;
            }
        }

        /// <inheritdoc cref="IServicePeriodOverrideRepository.GetServicePeriodOverridesAsync"/>
        [Trace]
        public async Task<IList<ServicePeriod>> GetServicePeriodOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var isPerformanceHybridModelFeatureEnabled = _featureRepository
                .IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;

            var optionEntities = await GetOptionEntitiesAsync(companyId, optionIds, isPerformanceHybridModelFeatureEnabled);
            var awardData = await GetAwardDataAsync(companyId, awardIds, isPerformanceHybridModelFeatureEnabled);

            var awardEntities = MapToServicePeriods(awardData, isPerformanceHybridModelFeatureEnabled);

            optionEntities.AddRange(awardEntities);

            return optionEntities
                .OrderBy(x => x.GrantNumber)
                .ThenBy(x => x.AsOfDate)
                .ToList();
        }

        /// <summary>
        /// Gets the option entities for service period overrides
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="optionIds"></param>
        /// <param name="isPerformanceHybridModelFeatureEnabled"></param>
        /// <returns></returns>
        [Trace]
        private async Task<List<ServicePeriod>> GetOptionEntitiesAsync(long companyId, long[] optionIds, bool isPerformanceHybridModelFeatureEnabled) {
            return await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                 .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES.Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_OPTION)), Option => Option.GRANTID, Override => Override.AWARDID,
                    (Option, Override) => new { Option, Override }
                )
                .Select(servicePeriod => new ServicePeriod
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
                    MetricNumber = isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.MetricNumber : null,
                    GrantTypeCode = servicePeriod.Option.OPTIONTYPECODE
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
        private async Task<IEnumerable<dynamic>> GetAwardDataAsync(long companyId, long[] awardIds, bool isPerformanceHybridModelFeatureEnabled)
        {
            return await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                .LeftJoin(context.EMS_SERVICE_PERIOD_OVERRIDES
                    .Where(servicePeriodOverride => servicePeriodOverride.AWARDTYPE.ToUpper().Equals(AWARDTYPE_RESTRICTION)),
                    Award => Award.RSAWARDID,
                    Override => Override.AWARDID,
                    (Award, Override) => new { Award, Override })
                .Select(servicePeriod => new
                {
                    servicePeriod.Award.RSAWARDID,
                    servicePeriod.Override.SERVICEPERIODOVERRIDEID,
                    servicePeriod.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    servicePeriod.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    servicePeriod.Award.EMS_EQUITYHOLDER.LASTNAME,
                    servicePeriod.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    servicePeriod.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    servicePeriod.Award.AWARDNUMBER,
                    servicePeriod.Override.ASOFDATE,
                    servicePeriod.Override.SERVICEPERIODBEGINDATE,
                    servicePeriod.Override.SERVICEPERIODENDDATE,
                    servicePeriod.Override.MetricNumber,
                    servicePeriod.Award.PERFAWARDTYPEID,
                    UNAMORTIZEDEXPENSE = !isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.RECOGNIZEUNAMTEXP : null,
                    VESTINGDATE = isPerformanceHybridModelFeatureEnabled ? servicePeriod.Override.VestingDate : null,
                    servicePeriod.Award.RESTRICTEDSTOCKTYPECODE,
                    AUTOGENERATED = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == servicePeriod.Award.PERFSCHEDULEID).Max(y => y.AUTOGENERATED).ToUpper().Equals("Y"),
                    ISHYBRIDMODEL = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == servicePeriod.Award.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL).ToUpper().Equals("Y")
                })
                .ToListAsync();
        }

        /// <summary>
        /// Maps the award entity object to award business object
        /// </summary>
        /// <param name="awardData"></param>
        /// <param name="isPerformanceHybridModelFeatureEnabled"></param>
        /// <returns></returns>
        [Trace]
        private List<ServicePeriod> MapToServicePeriods(IEnumerable<dynamic> awardData, bool isPerformanceHybridModelFeatureEnabled)
        {
            var awardTranslator = new AwardEnumTranslator();
            var awardOptionFactory = new AwardOptionFactory();

            List<ServicePeriod> servicePeriods = new List<ServicePeriod>();

            foreach (var servicePeriod in awardData)
            {
                var perfAwardType = awardTranslator.TranslatePerformanceAwardType((int)servicePeriod.PERFAWARDTYPEID);
                var awardType = awardTranslator.TranslateBankingToHybridAwardType(
                    awardOptionFactory.Construct(
                        awardTranslator.TranslateAwardType(servicePeriod.RESTRICTEDSTOCKTYPECODE),
                        perfAwardType,
                        servicePeriod.AUTOGENERATED).AwardType,
                    servicePeriod.ISHYBRIDMODEL, isPerformanceHybridModelFeatureEnabled);

                var servicePeriodEntity = new ServicePeriod
                {
                    AwardId = (long)servicePeriod.RSAWARDID,
                    OverrideId = (long)servicePeriod.SERVICEPERIODOVERRIDEID,
                    FirstName = servicePeriod.FIRSTNAME,
                    MiddleName = servicePeriod.MIDDLENAME,
                    LastName = servicePeriod.LASTNAME,
                    OwnerName = servicePeriod.OWNERNAME,
                    EquityHolderCode = servicePeriod.EQUITYHOLDERCODE,
                    GrantNumber = servicePeriod.AWARDNUMBER,
                    AsOfDate = servicePeriod.ASOFDATE,
                    BeginDate = servicePeriod.SERVICEPERIODBEGINDATE,
                    EndDate = servicePeriod.SERVICEPERIODENDDATE,
                    UnamortizedExpense = servicePeriod.UNAMORTIZEDEXPENSE,
                    VestingDate = servicePeriod.VESTINGDATE,
                    MetricNumber = isPerformanceHybridModelFeatureEnabled && awardType.IsPerformanceHybridGrant() ? (short?)servicePeriod.MetricNumber : null,
                    GrantTypeCode = servicePeriod.RESTRICTEDSTOCKTYPECODE
                };

                servicePeriods.Add(servicePeriodEntity);
            }

            return servicePeriods;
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
