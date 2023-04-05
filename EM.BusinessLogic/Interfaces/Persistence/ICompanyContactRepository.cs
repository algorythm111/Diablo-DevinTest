using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyContactRepository
    {
        Task<(int totalCount, IList<CompanyContact> pageData)> GetCompanyContacts(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        Task<ISaveResult> CreateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken);
        Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default);
        Task<ISaveResult> UpdateCompanyContact(CompanyContact companyContact, int companyId, int userId, CancellationToken cancellationToken);
        Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default);
    }
}
