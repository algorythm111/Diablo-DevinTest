using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.Links
{
    public class PIURepurchaseLink : LinkBase
    {
        public decimal StockRepurchaseId { get; set; } 
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.PIURepurchase;

        [Transaction]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
