using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Interfaces.Services;
using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class DynamicRecipient : RecipientBase
    {
        public RecipientDynamicType DynamicType { get; set; }
        public IList<ILink> Links { get; set; }

        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal packageId, decimal userId)
        {
            return documentManagementService.AddNewRecipient(this, packageId, userId);
        }

        public override decimal Update(IDocumentManagementService documentManagementService, decimal companyId, decimal packageId, decimal userId)
        {
            return documentManagementService.UpdateRecipient(this, companyId, packageId, userId);
        }
    }
}
