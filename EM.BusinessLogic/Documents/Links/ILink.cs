using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Links
{
    public interface ILink
    {
        decimal? Id { get; set; }
        decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId);
        RecipientLinkType RecipientLinkType { get; }
    }
}
