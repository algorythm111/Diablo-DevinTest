using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Companies;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public interface ICompanyContactService
    {
        Task<CompanyContact> GetCompanyContact(int companyId, int id, CancellationToken cancellationToken = default);
        Task<(int filterCount, IList<CompanyContact> pageData)> GetCompanyContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default);
        Task<ISaveResult> CreateCompanyContact(CompanyContact bo, int companyID, int userID, CancellationToken cancellationToken = default);
        Task<ISaveResult> UpdateCompanyContact(CompanyContact bo, int companyID, int userID, CancellationToken cancellationToken = default);
        Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default);
    }
}