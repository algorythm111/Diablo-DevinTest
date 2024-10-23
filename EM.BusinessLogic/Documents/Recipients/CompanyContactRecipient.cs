using EM.BusinessLogic.Interfaces.Services;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class CompanyContactRecipient : RecipientBase
    {
        public decimal CompanyContactId { get; set; }

        [Trace]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.AddNewRecipient(this, packageId, userId);
        }

        [Trace]
        public override decimal Update(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.UpdateRecipient(this, packageId, userId);
        }
    }
}
