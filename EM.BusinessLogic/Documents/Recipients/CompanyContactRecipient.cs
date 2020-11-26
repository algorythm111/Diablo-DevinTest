using EM.BusinessLogic.Interfaces.Services;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class CompanyContactRecipient : RecipientBase
    {
        public decimal CompanyContactId { get; set; }

        [Transaction]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.AddNewRecipient(this, packageId, userId);
        }

        [Transaction]
        public override decimal Update(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.UpdateRecipient(this, packageId, userId);
        }
    }
}
