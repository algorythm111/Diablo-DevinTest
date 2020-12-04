using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.Links
{
    public class CompanyContactLink : LinkBase
    {
        public decimal CompanyContactId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.CompanyContact;

        [Transaction]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
