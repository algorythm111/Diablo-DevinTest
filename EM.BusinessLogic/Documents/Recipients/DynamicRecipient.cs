using EM.BusinessLogic.Documents.Links;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO.Documents.Enums;
using Datadog.Trace.Annotations;
using System.Collections.Generic;

namespace EM.BusinessLogic.Documents.Recipients
{
    public class DynamicRecipient : RecipientBase
    {
        public RecipientDynamicType DynamicType { get; set; }
        public IList<ILink> Links { get; set; }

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
