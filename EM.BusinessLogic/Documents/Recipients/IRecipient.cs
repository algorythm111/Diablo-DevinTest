using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Recipients
{
    public interface IRecipient
    {
        RecipientAuth Authentication { get; set; }
        string Email { get; set; }
        string FirstName { get; set; }
        decimal? Id { get; set; }
        string LastName { get; set; }
        ushort RecipientIndex { get; set; }
        ushort SignOrder { get; set; }
        string Phone { get; set; }
        RecipientRole Role { get; set; }

        decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId);
        decimal Update(IDocumentManagementService documentManagementService, decimal companyId, decimal packageId, decimal userId);
    }
}
