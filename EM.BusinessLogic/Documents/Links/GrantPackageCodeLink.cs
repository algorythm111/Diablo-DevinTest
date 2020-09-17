using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;

namespace EM.BusinessLogic.Documents.Links
{
    public class GrantPackageCodeLink : LinkBase
    {
        public decimal GrantPackageCodeId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.GrantPackageCode;

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
