using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions;
using EM.Entities.Awards;
using EM.Entities.EquityHolderAttribute;
using LinqKit;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    /// <summary>
    /// Defining the contract for working with Custom Attribute Filter Repository.
    /// </summary>
    public class CustomAttributeFilterRepository : SessionInfoRepository, ICustomAttributeFilterRepository
    {
        public CustomAttributeFilterRepository(IOracleContext dbContext) : base(dbContext)
        {

        }

        /// <inheritdoc cref="ICustomAttributeFilterRepository.GetFilteredEquityHolders"/>
        [Trace]
        public async Task<List<decimal>> GetFilteredEquityHolders(List<CustomAttributeFilter> participantAttributeFilters, long companyId)
        {
            var equityHolderPredicate = PredicateBuilder.True<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>();
            foreach (var participantAttributeFilter in participantAttributeFilters)
            {
                equityHolderPredicate = equityHolderPredicate.And(mapping => mapping.EQUITYHOLDERATTRIBUTEID == participantAttributeFilter.Attributeid &&
                    mapping.COMPANYID == companyId &&
                    participantAttributeFilter.AttributeValues
                        .Contains(mapping.EQUITYHOLDERATTRIBUTEVALUE));     
            }

            var filteredEquityHolders = await context.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING.AsExpandable()
                .Where(equityHolderPredicate)
                .Select(mapping => mapping.EQUITYHOLDERID)
                .Distinct()
                .ToListAsync();

            return filteredEquityHolders;
        }

        /// <inheritdoc cref="ICustomAttributeFilterRepository.GetAwardsForCustomAttribute"/>
        [Trace]
        public async Task<List<long>> GetAwardsForCustomAttribute(List<CustomAttributeFilter> grantAttributes, long companyId)
        {
            var awardPredicate = PredicateBuilder.True<EMS_RS_AWARD>();

            foreach (var grantAttributeFilter in grantAttributes)
            {
               
                awardPredicate = awardPredicate.And(award => award.EMS_GRANT_ATTRIBUTE_RS_AWARDS.Any(mapping =>
                    mapping.GrantAttributeId == grantAttributeFilter.Attributeid &&
                    mapping.CompanyId == companyId &&
                    grantAttributeFilter.AttributeValues
                        .Select(v => v.ToLower())
                        .Contains(mapping.GrantAttributeValue.ToLower())));
               
            }

            var matchingAwards = await context.EMS_RS_AWARDS.AsExpandable()
                .Where(awardPredicate)
                .Select(x => (long)x.RSAWARDID)
                .Distinct()
                .ToListAsync();

            return matchingAwards;
        }
    }
}
