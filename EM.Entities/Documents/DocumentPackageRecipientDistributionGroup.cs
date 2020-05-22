using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientDistributionGroup : DOCUMENT_PACKAGE_RECIPIENT
    {
        public override DocumentRecipientType DocumentRecipientType { get { return DocumentRecipientType.DistributionGroup; } }
        public decimal DISTRIBUTIONGROUPID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_DistributionGroup { get; set; }
    }
}
