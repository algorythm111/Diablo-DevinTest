using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride;
using EM.BusinessLogic.Interfaces;
using LinqKit;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using static EM.DTO.BulkAccountingUpdate.Enum.BulkAccountingEnum;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Results;
using EM.Entities.Results;
using EM.Entities.Awards;
using EM.Utilities.Extensions;
using EM.Entities.Plans;
using EM.BusinessLogic.Awards.Overrides;
using ForfeitureRateOverride = EM.BusinessLogic.BulkAccountingUpdate.Override.ForfeitureRateOverride.ForfeitureRateOverride;
using EM.BusinessLogic.BulkAccountingUpdate.Override.FairValueOverride;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with forfeiture Rate database operation.
    /// </summary>
    public class ForfeitureRateOverrideRepository : SessionInfoRepository, IForfeitureRateOverrideRepository
    {
        private const string INVALID_OVERRIDE = "Invalid Forfeiture Rate Overrides";
        private const string ASOFDATE_ALREADY_EXISTS = "An override already exists for that date. The existing record must be deleted to add a new record for that date.";
        private readonly IFeatureRepository _featureRepository;
        public ForfeitureRateOverrideRepository(IOracleContext dbContext, IFeatureRepository featureRepository)
           : base(dbContext)
        {
            _featureRepository = featureRepository;

        }

        /// <inheritdoc cref="IForfeitureRateOverrideRepository.GetForfeitureRateOverrideAsync(long, long[], long[])"/>
        [Trace]
        public async Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverrideAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var isPerformanceHybridModel = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
               .AsNoTracking()
               .AsExpandable()
               .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                .LeftJoin(context.EMS_FORFEITURE_EXP_PERCENTAGES, Option => new { grantId = (long?)Option.GRANTID, optionCode = Option.OPTIONTYPECODE }, Override => new { grantId = (long?)Override.AWARDID, optionCode = Override.AWARDTYPE },
                   (Option, Override) => new { Option, Override })
                .Select(forfeitureRateOverride => new ForfeitureRateOverride
                {
                    OptionId = (long)forfeitureRateOverride.Option.GRANTID,
                    ForfeitureRateId = (long)forfeitureRateOverride.Override.FORFEITUREEXPPCTID,
                    ForfeiturePercentage = forfeitureRateOverride.Override.FORFEITUREPCT,
                    VestingDate = isPerformanceHybridModel ? forfeitureRateOverride.Override.VESTINGDATE : null,
                    MetricNumber = isPerformanceHybridModel ? (short?)forfeitureRateOverride.Override.METRICNUMBER : null,
                    AwardType = forfeitureRateOverride.Option.OPTIONTYPECODE,
                    FirstName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = forfeitureRateOverride.Option.GRANTNUMBER,
                    AsOfDate = forfeitureRateOverride.Override.ASOFDATE,
                    IsPerformanceHybridModel = isPerformanceHybridModel
                })
                .ToListAsync();


            var awardEntities = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                 .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                 .LeftJoin(context.EMS_FORFEITURE_EXP_PERCENTAGES, Award => new { rsawardId = (long?)Award.RSAWARDID, stockTypeCode = Award.RESTRICTEDSTOCKTYPECODE }, Override => new { rsawardId = (long?)Override.AWARDID, stockTypeCode = Override.AWARDTYPE },
                    (Award, Override) => new { Award, Override })
                .Select(forfeitureRateOverride => new ForfeitureRateOverride
                {
                    AwardId = (long)forfeitureRateOverride.Award.RSAWARDID,
                    PerformanceAwardTypeId = (int)forfeitureRateOverride.Award.PERFAWARDTYPEID,
                    IsAutogenerated = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == forfeitureRateOverride.Award.PERFSCHEDULEID).Max(y => y.AUTOGENERATED).ToUpper().Equals("Y"),
                    IsHybridModel = context.EMS_PERF_SCHEDULES.Where(y => y.PERFSCHEDULEID == forfeitureRateOverride.Award.PERFSCHEDULEID).Max(y => y.HYBRIDMODEL).ToUpper().Equals("Y"),
                    ForfeitureRateId = (long)forfeitureRateOverride.Override.FORFEITUREEXPPCTID,
                    ForfeiturePercentage = forfeitureRateOverride.Override.FORFEITUREPCT,
                    VestingDate = isPerformanceHybridModel ? forfeitureRateOverride.Override.VESTINGDATE : null,
                    AwardType = forfeitureRateOverride.Award.RESTRICTEDSTOCKTYPECODE,
                    FirstName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = forfeitureRateOverride.Award.AWARDNUMBER,
                    AsOfDate = forfeitureRateOverride.Override.ASOFDATE,
                    IsPerformanceHybridModel = isPerformanceHybridModel,
                    PerformanceCycle = isPerformanceHybridModel ? forfeitureRateOverride.Override.EMS_PERF_SCHEDULE.SCHEDULENAME : null,
                    MetricName = isPerformanceHybridModel ? forfeitureRateOverride.Override.EMS_PERF_SEGMENT_METRIC.METRICNAME : null,
                    MetricNumber = isPerformanceHybridModel ? (short?)forfeitureRateOverride.Override.EMS_PERF_SEGMENT_METRIC.UNIQUEMETRICID : null,
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderBy(x => x.GrantNumber).ThenBy(x => x.AsOfDate).ToList();
        }

        ///<inheritdoc cref="IForfeitureRateOverrideRepository.UpdateForfeitureRateOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> UpdateForfeitureRateOverridesAsync(IList<ForfeitureRateOverrideUpdate> forfeitureRateOverrides, long userId, long companyId)
        {
            if (forfeitureRateOverrides == null)
                return ResultErrorFactory.GetErrorResult(INVALID_OVERRIDE);

            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var overrideIds = forfeitureRateOverrides.Select(forfeitureRateOverride => forfeitureRateOverride.ForfeitureRateId);
            var optionIds = forfeitureRateOverrides.Where(sp => sp.OptionId != null).Select(sp => sp.OptionId);
            var awardIds = forfeitureRateOverrides.Where(sp => sp.AwardId != null).Select(sp => sp.AwardId);
            var grantIds = optionIds.Concat(awardIds);
            var asOfDates = forfeitureRateOverrides.Select(sp => sp.AsOfDate);

            var duplicatesinSelectedRows = forfeitureRateOverrides.GroupBy(x => new { x.AsOfDate, x.VestingDate, x.AwardId }).Any(g => g.Count() > 1) ? ResultErrorFactory.GetErrorResult(ASOFDATE_ALREADY_EXISTS): null;

            if (duplicatesinSelectedRows != null)
                return duplicatesinSelectedRows;

            var existingForfeitureRateOverrides = await context.EMS_FORFEITURE_EXP_PERCENTAGES
                .Where(forfeitureRateOverride => grantIds.Contains((long)forfeitureRateOverride.AWARDID) && asOfDates.Contains((DateTime)forfeitureRateOverride.ASOFDATE) && forfeitureRateOverride.COMPANYID == companyId)
                .ToListAsync();

            var duplicateResult = forfeitureRateOverrides
                .Select(forfeitureRateOverride => HasDuplicateAsOfDate(forfeitureRateOverride.AwardId ?? forfeitureRateOverride.OptionId, forfeitureRateOverride.AsOfDate, forfeitureRateOverride.VestingDate, existingForfeitureRateOverrides, (long)forfeitureRateOverride.ForfeitureRateId))
                .FirstOrDefault(res => res != null);

            if (duplicateResult != null)
                return duplicateResult;

            var ForfeitureRateEntities = await context.EMS_FORFEITURE_EXP_PERCENTAGES.Where(s => overrideIds.Contains((long)s.FORFEITUREEXPPCTID) && companyId == s.COMPANYID).ToListAsync();

            foreach (var ForfeitureRate in ForfeitureRateEntities)
            {
                var forfeitureRateOverrideRecord = forfeitureRateOverrides.FirstOrDefault(forfeitureRateOverride => forfeitureRateOverride.ForfeitureRateId == ForfeitureRate.FORFEITUREEXPPCTID);
                if (forfeitureRateOverrideRecord == null)
                    continue;
                ForfeitureRate.ASOFDATE = (DateTime)forfeitureRateOverrideRecord.AsOfDate;
                ForfeitureRate.FORFEITUREPCT = forfeitureRateOverrideRecord.ForfeiturePercentage;
                ForfeitureRate.LASTMODDATETIME = DateTime.Now;
                ForfeitureRate.LASTMODUSERID = userId;
                ForfeitureRate.VESTINGDATE = isPerformanceHybridModelFeatureEnabled ? forfeitureRateOverrideRecord.VestingDate : null;
            }

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;
        }

        ///<inheritdoc cref="IForfeitureRateOverrideRepository.CreateForfeitureRateOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> CreateForfeitureRateOverridesAsync(IList<ForfeitureRateOverrideCreate> forfeitureRateOverrides, long userId, long companyId)
        {

            if (forfeitureRateOverrides == null)
                return ResultErrorFactory.GetErrorResult(INVALID_OVERRIDE);
            var isPerformanceHybridModelFeatureEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var optionIds = forfeitureRateOverrides.Where(forfeitureRateOverride => forfeitureRateOverride.OptionId != null).Select(forfeitureRateOverride => forfeitureRateOverride.OptionId);
            var awardIds = forfeitureRateOverrides.Where(forfeitureRateOverride => forfeitureRateOverride.AwardId != null).Select(forfeitureRateOverride => forfeitureRateOverride.AwardId);
            var asOfDates = forfeitureRateOverrides.Select(forfeitureRateOverride => forfeitureRateOverride.AsOfDate);
            var grantIds = optionIds.Concat(awardIds);

            var existingForfeitureRateOverrides = await context.EMS_FORFEITURE_EXP_PERCENTAGES.Where(forfeitureRateOverride => grantIds.Contains((long)forfeitureRateOverride.AWARDID) && asOfDates.Contains(forfeitureRateOverride.ASOFDATE) && forfeitureRateOverride.COMPANYID==companyId).ToListAsync();

            foreach (var forfeitureRateOverride in forfeitureRateOverrides)
            {
                var grantId = (forfeitureRateOverride.AwardId ?? forfeitureRateOverride.OptionId);
                var forfeitureRateOverriderecord = existingForfeitureRateOverrides.FirstOrDefault(s => s.AWARDID == grantId && s.AWARDTYPE == forfeitureRateOverride.AwardType);
                await ProcessForfeitureRateOverride(grantId, forfeitureRateOverride, forfeitureRateOverriderecord, userId, companyId, isPerformanceHybridModelFeatureEnabled);
            }

            var result = new SaveResult();
            result.RecordsChanged += await context.SaveChangesAsync();
            return result;

        }

        /// <summary>
        /// Checks whether the forfeiture rate overrides has duplicate asofdate
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="asOfDate"></param>
        /// <param name="existingServicePeriodOverrides"></param>
        /// <returns></returns>
        [Trace]
        private ISaveResult HasDuplicateAsOfDate(long? grantId, DateTime? asOfDate, DateTime? vestingDate, List<EMS_FORFEITURE_EXP_PERCENTAGE> existingForfeitureRateOverrides, long forfeitureRateId)
        {
            return existingForfeitureRateOverrides.Any(f => f.AWARDID == grantId && f.ASOFDATE == asOfDate && f.VESTINGDATE == vestingDate && f.FORFEITUREEXPPCTID != forfeitureRateId)
                ? ResultErrorFactory.GetErrorResult(ASOFDATE_ALREADY_EXISTS)
                : null;
        }

        /// <summary>
        /// Helper method that Add(s) or update(s) forfeiture rate override
        /// </summary>
        /// <param name="grantId"></param>
        /// <param name="forfeitureRateOverride"></param>
        /// <param name="forfeitureRateOverrideRecord"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Trace]
        private async Task ProcessForfeitureRateOverride(long? grantId, ForfeitureRateOverrideCreate forfeitureRateOverride, EMS_FORFEITURE_EXP_PERCENTAGE forfeitureRateOverrideRecord, long userId, long companyId, bool isPerformanceHybridModelEnabled)
        {
            if (forfeitureRateOverrideRecord == null)
            {
                var overrideId = (await context.Database.SqlQuery<Int64>("SELECT SEQ_EMS_SVC_PERIOD_OVERRIDE.NEXTVAL FROM DUAL").FirstOrDefaultAsync()).ToInt();
                EMS_FORFEITURE_EXP_PERCENTAGE entity = new EMS_FORFEITURE_EXP_PERCENTAGE
                {
                    FORFEITUREEXPPCTID = overrideId,
                    FORFEITUREPCT = forfeitureRateOverride.ForfeiturePercentage,
                    AWARDID = grantId,
                    AWARDTYPE = forfeitureRateOverride.AwardType,
                    LASTMODDATETIME = System.DateTime.Now,
                    LASTMODUSERID = userId,
                    ASOFDATE = forfeitureRateOverride.AsOfDate.Value,
                    COMPANYID = companyId,
                };
                if (isPerformanceHybridModelEnabled)
                    entity.VESTINGDATE = forfeitureRateOverride.VestingDate;

                context.EMS_FORFEITURE_EXP_PERCENTAGES.Add(entity);
            }
            else
            {
                forfeitureRateOverrideRecord.FORFEITUREPCT = forfeitureRateOverride.ForfeiturePercentage;
                forfeitureRateOverrideRecord.ASOFDATE = forfeitureRateOverride.AsOfDate.Value;
                forfeitureRateOverrideRecord.LASTMODDATETIME = System.DateTime.Now;
                forfeitureRateOverrideRecord.LASTMODUSERID = userId;
                if (isPerformanceHybridModelEnabled)
                    forfeitureRateOverrideRecord.VESTINGDATE = forfeitureRateOverride.VestingDate;
            }
        }

        /// <inheritdoc cref="IForfeitureRateOverrideRepository.DeleteForfeitureRateOverridesAsync"/>
        [Trace]
        public async Task<ISaveResult> DeleteForfeitureRateOverridesAsync(long[] overrideIds, long companyId)
        {
            var forfeitureRateOverridesToDelete = await context.EMS_FORFEITURE_EXP_PERCENTAGES
                .AsExpandable()
                .Where(forfeitureRate => overrideIds.Contains((long)forfeitureRate.FORFEITUREEXPPCTID)
                            && forfeitureRate.COMPANYID == companyId)
                .ToListAsync();

            context.EMS_FORFEITURE_EXP_PERCENTAGES.RemoveRange(forfeitureRateOverridesToDelete);

            int recordsChanged = await context.SaveChangesAsync();
            return new SaveResult(recordsChanged);
        }
    }
}
