using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.ValuationAssumptions;
using EM.BusinessLogic.BulkAccountingUpdate.Override;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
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
            var fairValueOverrides = fairValueOverridesOption.Concat(fairValueOverridesAward).ToList();
            return fairValueOverrides;
        }
        private async Task<IList<FairValueOverride>> GetFairValueOverridesForAwards(long companyId, long[] awardIds, bool isPerformanceHybridEnabled)
        {

            var awards = await context.EMS_RS_AWARDS
                 .AsNoTracking()
                 .AsExpandable()
                  .Where(rsAward => rsAward.COMPANYID == companyId && awardIds.Contains((long)rsAward.RSAWARDID))
                  .LeftJoin(context.EMS_RS_FAIR_VALUE_DETAILS, Award => Award.RSAWARDID, Override => Override.AWARDID,
                     (Award, Override) => new { Award, Override }
                 )
                 .Select(fairValueOverride => new
                 {

                     AwardId = fairValueOverride.Award.RSAWARDID,
                     OverrideId = fairValueOverride.Override.RSFVID,
                     FirstName = fairValueOverride.Award.EMS_EQUITYHOLDER.FIRSTNAME,
                     MiddleName = fairValueOverride.Award.EMS_EQUITYHOLDER.MIDDLENAME,
                     LastName = fairValueOverride.Award.EMS_EQUITYHOLDER.LASTNAME,
                     OwnerName = fairValueOverride.Award.EMS_EQUITYHOLDER.OWNERNAME,
                     EquityHolderCode = fairValueOverride.Award.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                     GrantNumber = fairValueOverride.Award.AWARDNUMBER,
                     AsOfDate = (DateTime?)fairValueOverride.Override.ASOFDATE,
                     FairValue = fairValueOverride.Override.FAIRVALUE,
                     PurchasePrice = fairValueOverride.Override.PURCHASEPRICE,
                     VestDate = fairValueOverride.Override.TRANCHEDATE,
                     Metric = fairValueOverride.Override.METRIC,
                     MarketPrice = fairValueOverride.Override.FAIRMARKETVALUE
                 }).OrderBy(fairValueOverride => fairValueOverride.GrantNumber)
                 .ThenBy(fairValueOverride => fairValueOverride.AsOfDate)
                 .ToListAsync();

            var fairValueOverrides = new List<FairValueOverride>();
            foreach (var award in awards)
            {
                fairValueOverrides.Add(new FairValueOverride
                {
                    AwardId = (long)award.AwardId,
                    OverrideId = (long)award.OverrideId,
                    FirstName = award.FirstName,
                    MiddleName = award.MiddleName,
                    LastName = award.LastName,
                    OwnerName = award.OwnerName,
                    EquityHolderCode = award.EquityHolderCode,
                    GrantNumber = award.GrantNumber,
                    AsOfDate = award.AsOfDate,
                    FairValue = string.IsNullOrEmpty(award.FairValue) ? (decimal?)null : Convert.ToDecimal(award.FairValue),
                    PurchasePrice = string.IsNullOrEmpty(award.PurchasePrice) ? (decimal?)null : Convert.ToDecimal(award.PurchasePrice),
                    VestDate = isPerformanceHybridEnabled ? award.VestDate : null,
                    Metric = isPerformanceHybridEnabled ? award.Metric : null,
                    MarketPrice = string.IsNullOrEmpty(award.MarketPrice) ? (decimal?)null : Convert.ToDecimal(award.MarketPrice)
                });
            }
            return fairValueOverrides;
        }
        private async Task<IList<FairValueOverride>> GetFairValueOverridesForOptions(long companyId, long[] optionIds, bool isPerformanceHybridEnabled)
        {
            var options = await context.BS__EMS_OPTION_GRANTS
                .AsNoTracking()
                .AsExpandable()
                .Where(optionGrant => optionGrant.COMPANYID == companyId && optionIds.Contains((long)optionGrant.GRANTID))
                 .LeftJoin(context.EMS_OPTION_FAIR_VALUE_DETAILS, Option => Option.GRANTID, Override => Override.GRANTID,
                    (Option, Override) => new { Option, Override }
                )
                 .Select(fairValueOverride => new
                 {
                     GrantId = fairValueOverride.Option.GRANTID,
                     OverrideId = fairValueOverride.Override.OPTFVID,
                     FirstName = fairValueOverride.Option.EMS_EQUITYHOLDER.FIRSTNAME,
                     MiddleName = fairValueOverride.Option.EMS_EQUITYHOLDER.MIDDLENAME,
                     LastName = fairValueOverride.Option.EMS_EQUITYHOLDER.LASTNAME,
                     OwnerName = fairValueOverride.Option.EMS_EQUITYHOLDER.OWNERNAME,
                     EquityHolderCode = fairValueOverride.Option.EMS_EQUITYHOLDER.EQUITYHOLDERCODE,
                     GrantNumber = fairValueOverride.Option.GRANTNUMBER,
                     AsOfDate = fairValueOverride.Override.ASOFDATE,
                     FairValue = fairValueOverride.Override.FAIRVALUE,
                     VestDate = fairValueOverride.Override.TRANCHEENDDATE,
                     Metric = fairValueOverride.Override.METRIC,
                     MarketPrice = fairValueOverride.Override.MARKETPRICEATGRANT
                 }).OrderBy(fairValueOverride => fairValueOverride.GrantNumber)
                 .ThenBy(fairValueOverride => fairValueOverride.AsOfDate)
                 .ToListAsync();

            var fairValueOverrides = new List<FairValueOverride>();
            foreach (var option in options)
            {
                fairValueOverrides.Add(new FairValueOverride
                {
                    OptionId = (long)option.GrantId,
                    OverrideId = (long)option.OverrideId,
                    FirstName = option.FirstName,
                    MiddleName = option.MiddleName,
                    LastName = option.LastName,
                    OwnerName = option.OwnerName,
                    EquityHolderCode = option.EquityHolderCode,
                    GrantNumber = option.GrantNumber,
                    AsOfDate = option.AsOfDate,
                    FairValue = option.FairValue,
                    VestDate = isPerformanceHybridEnabled ? option.VestDate : null,
                    Metric = isPerformanceHybridEnabled ? option.Metric : null,
                    MarketPrice = option.MarketPrice
                });
            }
            return fairValueOverrides;
        }

    }
}
