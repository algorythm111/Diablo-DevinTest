using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Links
{
    public class StockOptionLink : LinkBase
    {
        public decimal GrantId { get; set; }

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
