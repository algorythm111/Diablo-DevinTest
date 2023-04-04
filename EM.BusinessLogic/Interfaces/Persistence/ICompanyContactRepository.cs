using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyContactRepository
    {
        bool IsEquityHolderContactExists(int companyId, int equityHolderId);
        bool IsValidDistributionGroupIds(int companyId, List<int> lookupIds);
        bool IsValidEquityHolderId(int companyId, int equityHolderId);
        bool IsValidJobTitleId(int companyId, int lookupId);
        Task<(int totalCount, IList<CompanyContact> pageData)> GetCompanyContacts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        Task<ISaveResult> CreateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken);
        Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default);
        Task<ISaveResult> UpdateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken);
        Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default);
    }
}
