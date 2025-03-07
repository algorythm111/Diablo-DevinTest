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

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with forfeiture Rate database operation.
    /// </summary>
    public class ForfeitureRateOverrideRepository : SessionInfoRepository, IForfeitureRateOverrideRepository
    {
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
                    MetricNumber = isPerformanceHybridModel ? (short?)forfeitureRateOverride.Override.METRICNUMBER :null,
                    AwardType = forfeitureRateOverride.Override.AWARDTYPE,
                    FirstName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = forfeitureRateOverride.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = forfeitureRateOverride.Option.GRANTNUMBER,
                    AsOfDate = forfeitureRateOverride.Override.ASOFDATE
                })
                .ToListAsync();


            var awardEntities = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                 .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                 .LeftJoin(context.EMS_FORFEITURE_EXP_PERCENTAGES, Award => new { rsawardId = (long?)Award.RSAWARDID, stockTypeCode = Award.RESTRICTEDSTOCKTYPECODE }, Override => new { rsawardId =(long?) Override.AWARDID, stockTypeCode = Override.AWARDTYPE },
                    (Award, Override) => new { Award, Override })
                .Select(forfeitureRateOverride => new ForfeitureRateOverride
                {
                    AwardId = (long)forfeitureRateOverride.Award.RSAWARDID,
                    ForfeitureRateId = (long)forfeitureRateOverride.Override.FORFEITUREEXPPCTID,
                    ForfeiturePercentage = forfeitureRateOverride.Override.FORFEITUREPCT,
                    VestingDate = isPerformanceHybridModel?forfeitureRateOverride.Override.VESTINGDATE:null,
                    MetricNumber = isPerformanceHybridModel?(short?)forfeitureRateOverride.Override.METRICNUMBER:null,
                    AwardType = forfeitureRateOverride.Override.AWARDTYPE,
                    FirstName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    MiddleName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    LastName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.LASTNAME,
                    OwnerName = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    EquityHolderCode = forfeitureRateOverride.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    GrantNumber = forfeitureRateOverride.Award.AWARDNUMBER,
                    AsOfDate = forfeitureRateOverride.Override.ASOFDATE
                })
                .ToListAsync();

            optionEntities.AddRange(awardEntities);

            return optionEntities.OrderBy(x => x.GrantNumber).ThenBy(x => x.AsOfDate).ToList();
        }
    }
}
