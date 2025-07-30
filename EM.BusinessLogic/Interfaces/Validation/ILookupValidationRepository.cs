using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface ILookupValidationRepository
    {
        Task<bool> IsValidLookupCategoryAsync(int lookupCategoryId, int companyId, CancellationToken cancellationToken = default);

        Task<bool> IsUniqueLookupAsync(int? lookupValueId, string value, string description, int lookupCategoryId, int companyId, CancellationToken cancellationToken = default);

        bool IsNotDuplicateExchangeRate(string state, List<LookupExchangeRateChangesChangeset> exchangeRates,
            int companyId);
    }
}