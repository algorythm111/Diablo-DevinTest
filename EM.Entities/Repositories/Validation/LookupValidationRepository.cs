using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.Entities.Enums;
using EM.Utilities.Extensions;

namespace EM.Entities.Repositories.Validation
{
    /// <summary>
    /// Used for accessing "user" things, such as security level.
    /// </summary>
    public class LookupValidationRepository : SessionInfoRepository, ILookupValidationRepository
    {
        private readonly IFeatureRepository _featureRepository;

        public LookupValidationRepository(IOracleContext dbContext, IFeatureRepository featureRepository) : base(dbContext)
        {
            _featureRepository = featureRepository;
        }

        /// <summary>  
        /// Lookup value cannot be the same for the same category. 
        /// For TerminationReason category the description also has to be unique.
        /// </summary>  
        /// <param name="lookupValueId">The ID of the lookup value.</param>  
        /// <param name="value">The value to validate.</param>  
        /// <param name="description">The description to validate.</param>  
        /// <param name="lookupCategoryId">The ID of the lookup category.</param>  
        /// <param name="companyId">The ID of the company.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>True if the value is not a duplicate; otherwise, false.</returns>  
        [Trace]
        public async Task<bool> IsUniqueLookupAsync(int? lookupValueId, string value, string description, int lookupCategoryId, int companyId, CancellationToken cancellationToken = default)
        {
            return !await context.BS__LOOKUP_VALUES.AnyAsync(
                x => x.LOOKUPCATEGORYID == lookupCategoryId &&
                     (x.COMPANYID == companyId || (lookupCategoryId == (int)LookupCategory.TerminationReason && x.COMPANYID == null)) &&
                     (x.LOOKUPID != lookupValueId || !lookupValueId.HasValue) &&
                     (x.VALUE.Equals(value.Trim()) || (description != null && lookupCategoryId == 8 && x.DESCRIPTION.ToUpper().Equals(description.Trim().ToUpper()))), cancellationToken);
        }

        /// <summary>  
        /// Checks whether the exchange rate change set has duplicates.  
        /// </summary>  
        /// <param name="state">The state of the operation (e.g., "edit").</param>  
        /// <param name="exchangeRates">The list of exchange rate changes.</param>  
        /// <param name="companyId">The ID of the company.</param>  
        /// <returns>True if there are no duplicates; otherwise, false.</returns>  
        [Trace]
        public bool IsNotDuplicateExchangeRate(string state, List<LookupExchangeRateChangesChangeset> exchangeRates, int companyId)
        {
            if (state.Equals("edit")) return true;

            var dates = exchangeRates.First();

            if (dates == null) return true;

            var sunday = dates.AsOf.StartOfWeek(DayOfWeek.Sunday);
            var saturday = dates.AsOf.EndOfWeek(DayOfWeek.Saturday);

            var entities =
                context.EMS_CURRENCY_EXCHANGE_RATES.Where(
                    a => a.COMPANYID == companyId && a.ASOFDATE >= sunday && a.ASOFDATE <= saturday).ToList();

            return !entities.Any();
        }

        /// <summary>
        /// Determines whether the specified lookup category is valid for the given company.
        /// </summary>
        /// <param name="lookupCategoryId">The ID of the lookup category to validate.</param>
        /// <param name="companyId">The ID of the company for which to validate the category.</param>
        /// <param name="cancellationToken">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>
        /// A task that represents the asynchronous operation. The task result contains <c>true</c> if the category is valid for the company; otherwise, <c>false</c>.
        /// </returns>
        [Trace]
        public async Task<bool> IsValidLookupCategoryAsync(int lookupCategoryId, int companyId, CancellationToken cancellationToken = default)
        {
            var categories = await GetCompanyLookupCategoriesAsync(companyId, cancellationToken);
            return categories.Contains((LookupCategory)lookupCategoryId);
        }

        [Trace]
        private async Task<HashSet<LookupCategory>> GetCompanyLookupCategoriesAsync(int companyId, CancellationToken cancellationToken = default)
        {
            var enabledFeatures = await _featureRepository.GetEnabledFeatureCodes(companyId, cancellationToken);
            var categories = Enum.GetValues(typeof(LookupCategory)).Cast<LookupCategory>();
            var result = categories.Where(category =>
            {
                switch (category)
                {
                    case LookupCategory.TaxGroup:
                        return enabledFeatures.Contains(FeatureCode.EnableTaxGroup);
                    case LookupCategory.TerminationReason:
                        return enabledFeatures.Contains(FeatureCode.EnhancedTermination);
                    default:
                        return true;
                }
            });

            return new HashSet<LookupCategory>(result);
        }
    }
}