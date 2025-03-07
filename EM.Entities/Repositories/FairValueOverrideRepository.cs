using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Helpers;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with fair value overrides bulk Updates DB operations
    /// </summary>
    public class FairValueOverrideRepository : SessionInfoRepository, IFairValueOverrideRepository
    {
        private readonly IFeatureRepository _featureRepository;

        public FairValueOverrideRepository(IOracleContext databaseContext, IFeatureRepository featureRepository) : base(databaseContext)
        {
            _featureRepository = featureRepository;
        }

        /// <inheritdoc cref="IFairValueOverrideRepository.GetFairValueOverridesAsync"/>
        [Trace]
        public async Task<IList<FairValueOverride>> GetFairValueOverridesAsync(long companyId, long[] awardIds, long[] optionIds)
        {
            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId).Enabled;
            var fairValueOverridesOption = await GetFairValueOverridesForOptions(companyId, optionIds, isPerformanceHybridEnabled);
            var fairValueOverridesAward = await GetFairValueOverridesForAwards(companyId, awardIds, isPerformanceHybridEnabled);
            return fairValueOverridesOption.Concat(fairValueOverridesAward).ToList();
        }

        private async Task<IList<FairValueOverride>> GetFairValueOverridesForAwards(long companyId, long[] awardIds, bool isPerformanceHybridEnabled)
        {
            var awardTranslator = new AwardEnumTranslator();
            var awards = await context.EMS_RS_AWARDS
                .AsNoTracking()
                .AsExpandable()
                .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                .LeftJoin(context.EMS_RS_FAIR_VALUE_DETAILS, Award => Award.RSAWARDID, Override => Override.AWARDID,
                    (Award, Override) => new { Award, Override })
                .Select(fairValueOverride => new
                {
                    fairValueOverride.Award.RSAWARDID,
                    fairValueOverride.Award.RESTRICTEDSTOCKTYPECODE,
                    fairValueOverride.Override.RSFVID,
                    fairValueOverride.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                    fairValueOverride.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                    fairValueOverride.Award.EMS_EQUITYHOLDER.LASTNAME,
                    fairValueOverride.Award.EMS_EQUITYHOLDER.OWNERNAME,
                    fairValueOverride.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    fairValueOverride.Award.AWARDNUMBER,
                    fairValueOverride.Override.ASOFDATE,
                    fairValueOverride.Override.FAIRVALUE,
                    fairValueOverride.Override.PURCHASEPRICE,
                    fairValueOverride.Override.TRANCHEDATE,
                    fairValueOverride.Override.METRIC,
                    fairValueOverride.Override.FAIRMARKETVALUE
                })
                .OrderBy(fairValueOverride => fairValueOverride.AWARDNUMBER)
                .ThenBy(fairValueOverride => fairValueOverride.ASOFDATE)
                .ToListAsync();

            return awards.Select(award => new FairValueOverride
            {
                AwardId = (long)award.RSAWARDID,
                OverrideId = (long)award.RSFVID,
                FirstName = award.FIRSTNAME,
                MiddleName = award.MIDDLENAME,
                LastName = award.LASTNAME,
                OwnerName = award.OWNERNAME,
                EquityHolderCode = award.EQUITYHOLDERCODE,
                GrantNumber = award.AWARDNUMBER,
                AsOfDate = award.ASOFDATE,
                FairValue = string.IsNullOrWhiteSpace(award.FAIRVALUE) ? (decimal?)null : Convert.ToDecimal(award.FAIRVALUE),
                PurchasePrice = string.IsNullOrWhiteSpace(award.PURCHASEPRICE) ? (decimal?)null : Convert.ToDecimal(award.PURCHASEPRICE),
                VestDate = isPerformanceHybridEnabled ? award.TRANCHEDATE : null,
                Metric = isPerformanceHybridEnabled && awardTranslator.TranslateAwardType(award.RESTRICTEDSTOCKTYPECODE).IsPerformance() ? award.METRIC : null,
                MarketPrice = string.IsNullOrWhiteSpace(award.FAIRMARKETVALUE) ? (decimal?)null : Convert.ToDecimal(award.FAIRMARKETVALUE)
            }).ToList();
        }

        private async Task<IList<FairValueOverride>> GetFairValueOverridesForOptions(long companyId, long[] optionIds, bool isPerformanceHybridEnabled)
        {
            var awardTranslator = new AwardEnumTranslator();
            var options = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                .LeftJoin(context.EMS_OPTION_FAIR_VALUE_DETAILS, Option => Option.GRANTID, Override => Override.GRANTID,
                    (Option, Override) => new { Option, Override })
                .Select(fairValueOverride => new
                {
                    fairValueOverride.Option.GRANTID,
                    fairValueOverride.Option.OPTIONTYPECODE,
                    fairValueOverride.Override.OPTFVID,
                    fairValueOverride.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                    fairValueOverride.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                    fairValueOverride.Option.EMS_EQUITYHOLDER.LASTNAME,
                    fairValueOverride.Option.EMS_EQUITYHOLDER.OWNERNAME,
                    fairValueOverride.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                    fairValueOverride.Option.GRANTNUMBER,
                    fairValueOverride.Override.ASOFDATE,
                    fairValueOverride.Override.FAIRVALUE,
                    fairValueOverride.Override.TRANCHEENDDATE,
                    fairValueOverride.Override.METRIC,
                    fairValueOverride.Override.MARKETPRICEATGRANT
                })
                .OrderBy(fairValueOverride => fairValueOverride.GRANTNUMBER)
                .ThenBy(fairValueOverride => fairValueOverride.ASOFDATE)
                .ToListAsync();

            return options.Select(option => new FairValueOverride
            {
                OptionId = (long)option.GRANTID,
                OverrideId = (long)option.OPTFVID,
                FirstName = option.FIRSTNAME,
                MiddleName = option.MIDDLENAME,
                LastName = option.LASTNAME,
                OwnerName = option.OWNERNAME,
                EquityHolderCode = option.EQUITYHOLDERCODE,
                GrantNumber = option.GRANTNUMBER,
                AsOfDate = option.ASOFDATE,
                FairValue = option.FAIRVALUE,
                VestDate = isPerformanceHybridEnabled ? option.TRANCHEENDDATE : null,
                Metric = isPerformanceHybridEnabled && awardTranslator.TranslateAwardType(option.OPTIONTYPECODE).IsPerformance() ? option.METRIC : null,
                MarketPrice = option.MARKETPRICEATGRANT
            }).ToList();
        }
    }
}
