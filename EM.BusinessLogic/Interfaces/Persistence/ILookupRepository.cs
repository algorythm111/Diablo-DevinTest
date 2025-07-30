using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ILookupRepository
    {
        IList<LookupCategoryDomain> GetLookups(int companyId, int userId, int roleId);
        IList<LookupCategoryDomain> GetEsppLookups(int companyId, int userId);
        LookupCategoryDomain GetEsppLookupCategoriesByLookupId(int lookupCategoryId, int companyId);
        LookupCategoryDomain GetLookupCategoriesByLookupId(int lookupCategoryId, int companyId, string searchText = null, int? limit = null, int[] exclude = null);
        LookupCategoryValueDomain GetLookupCategoryValueDomainByLookupValueId(int lookupValueId, int companyId);
        Task<ISaveResult> SaveLookupAsync(LookupCategoryValueDomain lookupValue, int companyId, int userId, int roleId, CancellationToken cancellationToken = default);
        ISaveResult SaveLookups(int lookupId, int companyId, int userId);
        Task<ISaveResult> DeleteLookups(int companyId, int lookupCategoryId, int[] lookupValueIds, CancellationToken ct = default);
        ISaveResult DeleteAllLookup(int lookupId, int companyId);
        LookupOptions GetLookupOptions(int companyId, int userId, int roleId);
        List<LookupExchangeRateDate> GetExchangeRates(int companyId);
        List<LookupExchangeRateDate> GetExchangeRateDetails(DateTime date, int companyId);
        ExchangeRateOptions GetExhcangeRateOptions(int companyId);
        ISaveResult SaveExchangeRates(LookupExchangeRateChanges exchangeRates, int compnayId, int userId);
    }
}