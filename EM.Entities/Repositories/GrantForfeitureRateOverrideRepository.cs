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

namespace EM.Entities.Repositories
{
    public class GrantForfeitureRateOverrideRepository: SessionInfoRepository, IGrantForfeitureRateOverrideRepository
    {
        /// <summary>
        /// Defining the contract for working with forfeiture Rate database operation.
        /// </summary>
        public GrantForfeitureRateOverrideRepository(IOracleContext dbContext)
           : base(dbContext)
        {
            
        }

        /// <inheritdoc cref="IGrantForfeitureRateOverrideRepository.GetForfeitureRateOverrideAsync(long, long[], long[])"/>
        [Trace]
        public async Task<IList<ForfeitureRateOverride>> GetForfeitureRateOverrideAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var validAwardTypes = new HashSet<string> { OptionType.I.ToString(), OptionType.N.ToString(), OptionType.CSAR.ToString(), OptionType.SSAR.ToString(), OptionType.PNQ.ToString() };
            var validRewardTypes = new HashSet<string>{RewardType.A.ToString(), RewardType.P.ToString(), RewardType.U.ToString(), RewardType.PSU.ToString(), RewardType.PSS.ToString(), RewardType.DSU.ToString(), RewardType.CRSU.ToString(), RewardType.CPSU.ToString(), RewardType.DIV.ToString(), RewardType.PIU.ToString() };
            var optionEntities = await context.BS__EMS_OPTION_GRANTS
               .AsNoTracking()
               .AsExpandable()
               .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                .LeftJoin(context.EMS_FORFEITURE_EXP_PERCENTAGES.Where(x=> validAwardTypes.Contains(x.AWARDTYPE)), Option => Option.GRANTID, Override => Override.AWARDID,
                   (Option, Override) => new { Option, Override })
                .Select(forfeitureRateOverride => new ForfeitureRateOverride
                {
                    OptionId = (long)forfeitureRateOverride.Option.GRANTID,
                    ForfeitureRateId = (long)forfeitureRateOverride.Override.FORFEITUREEXPPCTID,
                    ForfeiturePercentage= forfeitureRateOverride.Override.FORFEITUREPCT,
                    VestingDate = forfeitureRateOverride.Override.VESTINGDATE,
                    MetricNumber= (short)forfeitureRateOverride.Override.METRICNUMBER,
                    AwardType=forfeitureRateOverride.Override.AWARDTYPE,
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
                 .LeftJoin(context.EMS_FORFEITURE_EXP_PERCENTAGES.Where(x=>validRewardTypes.Contains(x.AWARDTYPE)), Award => Award.RSAWARDID, Override => Override.AWARDID,
                    (Award, Override) => new { Award, Override })
                .Select(forfeitureRateOverride => new ForfeitureRateOverride
                {
                    AwardId = (long)forfeitureRateOverride.Award.RSAWARDID,
                    ForfeitureRateId = (long)forfeitureRateOverride.Override.FORFEITUREEXPPCTID,
                    ForfeiturePercentage = forfeitureRateOverride.Override.FORFEITUREPCT,
                    VestingDate = forfeitureRateOverride.Override.VESTINGDATE,
                    MetricNumber = (short)forfeitureRateOverride.Override.METRICNUMBER,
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
