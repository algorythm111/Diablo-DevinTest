using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.Documents.Links
{
    public class BeneficiaryLink : LinkBase
    {
        public decimal LookupValueId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.Beneficiary;

        [Transaction]
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
