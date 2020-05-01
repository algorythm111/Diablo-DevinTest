using EM.DTO.Companies;

namespace EM.Services.Services.Interfaces
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public interface ICompanyContactService
    {
        ContactDTO CreateContact(int companyId, ContactDTO contactDTO);
    }
}