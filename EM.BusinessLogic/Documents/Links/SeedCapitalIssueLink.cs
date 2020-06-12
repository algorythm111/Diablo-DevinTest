using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Links
{
    public class SeedCapitalIssueLink : LinkBase
    {
        public decimal SeedCapitalIssuanceId { get; set; }

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
