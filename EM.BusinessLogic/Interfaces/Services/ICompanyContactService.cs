using EM.DTO.Common;
using EM.DTO.Companies;
using System.Collections.Generic;

namespace EM.Services.Services.Interfaces
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public interface ICompanyContactService
    {
        ContactDTO CreateContact(int companyId, ContactDTO contactDTO);
        List<string> ValidateContact(int companyId, ContactDTO contactDTO);
        (List<ContactDTO> pageData, int filterCount) GetContacts(int companyID, int pageSize, int page, Dictionary<string, List<string>> filters, SortDTO sort);
        void DeleteContact(int companyId, int companyContactId);
        ContactDTO GetContact(int id, int id1);
        ContactDTO UpdateContact(int companyID, ContactDTO contactDTO);
    }
}