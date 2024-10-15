using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Documents.Links
{
    public class CompanyContactLink : LinkBase
    {
        public decimal CompanyContactId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.CompanyContact;

        [Trace]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
