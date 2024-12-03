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
        LookupCategoryDomain GetLookupCategoriesByLookupId(int lookupCategoryId, int companyId);
        LookupCategoryValueDomain GetLookupCategoryValueDomainByLookupValueId(int lookupValueId, int companyId);
        ISaveResult SaveLookup(LookupCategoryValueDomain lookupValue, int companyId, int userId, int roleId);
        ISaveResult SaveLookups(int lookupId, int companyId, int userId);
        Task<ISaveResult> DeleteLookups(int companyId, int lookupCategoryId, int[] lookupValueIds, CancellationToken ct = default);
        ISaveResult DeleteAllLookup(int lookupId, int companyId);
        LookupOptions GetLookupOptions(int companyId, int userId, int roleId);
        List<LookupExchangeRateDate> GetExchangeRates(int companyId);
        List<LookupExchangeRateDate> GetExchangeRateDetails(DateTime date, int companyId);
        ExchangeRateOptions GetExhcangeRateOptions(int companyId);
        ISaveResult SaveExchangeRates(LookupExchangeRateChanges exchangeRates, int compnayId, int userId);
        LookupCategoryDomain GetJobTitleOptions(int companyId);
        LookupCategoryDomain GetDepartmentOptions(int companyId);
        LookupCategoryDomain GetExperienceGroups(int companyId);
    }
}