using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Common;
using EM.DTO.Companies;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ICompanyContactRepository
    {
        ContactInfoCompanyContact CreateCompanyContact(int companyId, CreateContactInfoContact companyContact);
        EquityHolderCompanyContact CreateCompanyContact(int companyId, CreateEquityHolderCompanyContact companyContact);
        (int totalCount, List<ICompanyContact> pageData) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        Task<(int totalCount, List<CompanyContactList> pageData)> GetContactsAsync(int companyId, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        ISaveResult DeleteContact(int companyId, int companyContactId);
        ICompanyContact GetContact(int companyId, int id);
        bool ContactExists(int companyId, int equityHolderId);
        ContactInfoCompanyContact UpdateContact(int companyID, UpdateContactInfoContact updateCompanyContact);
        EquityHolderCompanyContact UpdateContact(int companyID, UpdateEquityHolderCompanyContact updateCompanyContact);
    }
}
