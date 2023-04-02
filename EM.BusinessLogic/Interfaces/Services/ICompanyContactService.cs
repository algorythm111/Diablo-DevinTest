using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using System;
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
        ISaveResultOfT<CompanyContactDTO> CreateContact(EquityHolderCompanyContact equityHolderCompanyContact);
        ISaveResultOfT<CompanyContactDTO> CreateContact(ContactInfoCompanyContact contactInfoCompanyContact);
        CompanyContactDTO GetContact(int companyId, int id);
        Task<CompanyContactListDTO> GetCompanyContactAsync(int companyId, int id, CancellationToken cancellationToken = default);
        [Obsolete]
        (List<CompanyContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        Task<(IList<CompanyContactListDTO> pageData, int filterCount)> GetContactsAsync(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort, CancellationToken cancellationToken = default);
        ISaveResultOfT<CompanyContactDTO> UpdateContact(EquityHolderCompanyContact equityHolderCompanyContact);
        ISaveResultOfT<CompanyContactDTO> UpdateContact(ContactInfoCompanyContact contactInfoCompanyContact);
        Task<ISaveResult> DeleteContact(int companyId, int companyContactId, CancellationToken cancellationToken = default);
        CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact equityHolderCompanyContact);
        CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact equityHolderCompanyContact, LookupCategoryDomain companyTitles);
        CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact contactInfoCompanyContact);
        CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact contactInfoCompanyContact, LookupCategoryDomain companyTitles);
        Task<List<EquityHolderSlice>> GetEquityHolders(int companyId, string searchTerm, int count, CancellationToken cancellationToken = default);
    }
}