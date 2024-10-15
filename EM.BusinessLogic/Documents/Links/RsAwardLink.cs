using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Documents.Links
{
    public class RsAwardLink : LinkBase
    {
        public decimal RsAwardId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.RsAward;

        [Trace]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
