using EM.BusinessLogic.Documents.Enums;
using EM.BusinessLogic.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Links
{
    public class DistributionGroupLink : LinkBase
    {
        public decimal DistributionGroupId { get; set; }
        public override RecipientLinkType RecipientLinkType { get; } = RecipientLinkType.DistributionGroup;
        public override decimal AddNew(IDocumentManagementService documentManagementService, decimal recipientId, decimal userId)
        {
            return documentManagementService.AddNewLink(this, recipientId, userId);
        }
    }
}
