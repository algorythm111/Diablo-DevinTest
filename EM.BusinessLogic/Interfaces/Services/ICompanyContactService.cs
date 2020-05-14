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
        CompanyContactDTO CreateContact(int companyId, CompanyContactDTO contactDTO);
        List<string> ValidateContact(int companyId, CompanyContactDTO contactDTO);
        (List<CompanyContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        void DeleteContact(int companyId, int companyContactId);
        CompanyContactDTO GetContact(int id, int id1);
        CompanyContactDTO UpdateContact(int companyID, CompanyContactDTO contactDTO);
    }
}