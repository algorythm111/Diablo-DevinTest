using System.Collections.Generic;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ILookupValidationRepository
    {
        bool IsNotDuplicate(int? lookupValueId, string value, string description, int lookupCategoryId, int companyId);

        bool IsNotDuplicateExchangeRate(string state, List<LookupExchangeRateChangesChangeset> exchangeRates,
            int companyId);
    }
}