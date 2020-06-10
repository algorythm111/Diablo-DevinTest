using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkDistributionGroup : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentRecipientLinkType DocumentRecipientLinkType { get { return DocumentRecipientLinkType.DistributionGroup; } }
        public decimal DISTRIBUTIONGROUPLOOKUPID { get; set; }

        public virtual BS__LOOKUP_VALUE DISTRIBUTIONGROUP { get; set; }
    }
}
