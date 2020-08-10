using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class CompanyContactRecipient : RecipientBase
    {
        public decimal CompanyContactId { get; set; }

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.AddNewRecipient(this, packageId, userId);
        }

        public override decimal Update(IDocumentManagementService documentManagementService, decimal companyId, decimal packageId, decimal userId)
        {
            return documentManagementService.UpdateRecipient(this, packageId, userId);
        }
    }
}
