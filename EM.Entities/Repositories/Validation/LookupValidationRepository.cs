using System;
using System.Collections.Generic;
using System.Linq;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Entities.Repositories.Validation
{
    /// <summary>
    /// Used for accessing "user" things, such as security level.
    /// </summary>
    public class LookupValidationRepository : SessionInfoRepository, ILookupValidationRepository
    {
        public LookupValidationRepository(IOracleContext dbContext) : base(dbContext)
        {
        }

        /// <summary>
        // look value cannot be same for same category
        /// </summary>
        /// <param name="lookupValueId"></param>
        /// <param name="lookupCategoryId"></param>
        /// <param name="companyId"></param>
        /// <param name="value"></param>
        /// <param name="description"></param>
        /// <param name="validateDescription"></param>
        /// <returns></returns>
        [Transaction]
        public bool IsNotDuplicate(int? lookupValueId, string value, string description, int lookupCategoryId, int companyId)
        {
            return !context.BS__LOOKUP_VALUES.Any(
                x => x.LOOKUPCATEGORYID == lookupCategoryId &&
                     (x.COMPANYID == companyId || (lookupCategoryId == 8 && x.COMPANYID == null)) &&
                     (x.LOOKUPID != lookupValueId || !lookupValueId.HasValue) &&
                     (x.VALUE.Equals(value.Trim()) || (description != null && lookupCategoryId == 8 && x.DESCRIPTION.ToUpper().Equals(description.Trim().ToUpper()))));
        }

        /// <summary>
        /// check whether the exchange rate change set has duplicates
        /// </summary>
        /// <param name="state"></param>
        /// <param name="exchangeRates"></param>
        /// <param name="companyId"></param>
        /// <returns></returns>
        [Transaction]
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
    }
}