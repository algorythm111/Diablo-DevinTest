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
    }
}