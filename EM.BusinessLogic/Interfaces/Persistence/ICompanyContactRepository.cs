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
        ContactInfoCompanyContact CreateCompanyContact(int companyId, CreateContactInfoContact companyContact);
        EquityHolderCompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact);
        [Obsolete]
        (int totalCount, List<ICompanyContact> pageData) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        Task<(int totalCount, IList<CompanyContactList> pageData)> GetContactsAsync(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default);
        ICompanyContact GetContact(int companyId, int id);
        bool ContactExists(int companyId, int equityHolderId);
        bool EquityHolderExists(int companyId, int equityHolderId);
        ContactInfoCompanyContact UpdateContact(int companyID, UpdateContactInfoContact updateCompanyContact);
        EquityHolderCompanyContact UpdateContact(int companyID, UpdateEquityHolderCompanyContact updateCompanyContact);
        Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default);
    }
}
