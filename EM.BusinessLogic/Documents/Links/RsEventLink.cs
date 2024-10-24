using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Documents.Links
{
    public class RsEventLink : LinkBase
    {
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.RsEvent;
        public int RsTaxableEventId { get; set; }

        [Trace]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
