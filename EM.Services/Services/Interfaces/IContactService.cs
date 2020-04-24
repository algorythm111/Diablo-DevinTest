using EM.DTO.Companies;

namespace EM.Services.Services.Interfaces
{
    /// <summary>
    /// Manage company contacts
    /// </summary>
    public interface IContactService
    {
        ContactDTO CreateContact(ContactDTO contactDTO);
    }
}