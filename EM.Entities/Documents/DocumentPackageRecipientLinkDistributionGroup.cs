using EM.DTO.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkDistributionGroup : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.DistributionGroup; } }
        public decimal DISTRIBUTIONGROUPLOOKUPID { get; set; }

        public virtual BS__LOOKUP_VALUE DISTRIBUTIONGROUP { get; set; }
    }
}
