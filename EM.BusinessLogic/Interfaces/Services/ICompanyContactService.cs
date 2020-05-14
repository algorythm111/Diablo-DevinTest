using EM.BusinessLogic.CompanyContacts;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Lookup;
using EM.DTO.Common;
using EM.DTO.Companies;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Services
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public interface ICompanyContactService
    {
        ISaveResultOfT<CompanyContactDTO> CreateContact(int companyId, CompanyContactDTO contactDTO);
        ISaveResultOfT<CompanyContactDTO> CreateContact(EquityHolderCompanyContact equityHolderCompanyContact);
        ISaveResultOfT<CompanyContactDTO> CreateContact(ContactInfoCompanyContact contactInfoCompanyContact);
        CompanyContactDTO GetContact(int id, int id1);
        (List<CompanyContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        ISaveResultOfT<CompanyContactDTO> UpdateContact(int companyID, CompanyContactDTO contactDTO);
        ISaveResultOfT<CompanyContactDTO> UpdateContact(EquityHolderCompanyContact equityHolderCompanyContact);
        ISaveResultOfT<CompanyContactDTO> UpdateContact(ContactInfoCompanyContact contactInfoCompanyContact);
        void DeleteContact(int companyId, int companyContactId);
        CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact equityHolderCompanyContact);
        CompanyContactDTO CreateContactDTO(EquityHolderCompanyContact equityHolderCompanyContact, LookupCategoryDomain companyTitles);
        CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact contactInfoCompanyContact);
        CompanyContactDTO CreateContactDTO(ContactInfoCompanyContact contactInfoCompanyContact, LookupCategoryDomain companyTitles);
    }
}