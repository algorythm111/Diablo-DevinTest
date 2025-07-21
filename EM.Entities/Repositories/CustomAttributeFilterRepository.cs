using Datadog.Trace.Annotations;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions;
using EM.Entities.Awards;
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

        /// <inheritdoc cref="ICustomAttributeFilterRepository.GetAwardsForCustomAttribute"/>
        [Trace]
        public async Task<List<long>> GetAwardsForCustomAttribute(List<CustomAttributeFilter> grantAttributes, long companyId)
        {
            var awardPredicate = PredicateBuilder.True<EMS_RS_AWARD>();

            foreach (var grantAttributeFilter in grantAttributes)
            {
                if (long.TryParse(grantAttributeFilter.Attributeid, out long attributeId))
                {
                    awardPredicate = awardPredicate.And(award => award.EMS_GRANT_ATTRIBUTE_RS_AWARDS.Any(mapping =>
                        mapping.GrantAttributeId == attributeId &&
                        mapping.CompanyId == companyId &&
                        grantAttributeFilter.AttributeValues
                            .Select(v => v.ToLower())
                            .Contains(mapping.GrantAttributeValue.ToLower())));
                }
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
