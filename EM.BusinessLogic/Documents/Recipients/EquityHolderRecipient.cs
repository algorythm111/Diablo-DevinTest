using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class EquityHolderRecipient : RecipientBase
    {
        public decimal EquityHolderId { get; set; }

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.AddNewRecipient(this, packageId, userId);
        }
    }
}
