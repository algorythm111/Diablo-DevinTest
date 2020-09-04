using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Links
{
    public abstract class LinkBase : ILink
    {
        public decimal? Id { get; set; }
        public abstract decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId);
        public abstract RecipientLinkType RecipientLinkType { get; }
    }
}
