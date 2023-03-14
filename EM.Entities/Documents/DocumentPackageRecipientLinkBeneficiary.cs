using EM.DTO.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkBeneficiary : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.Beneficiary; } }
        public decimal LOOKUPID { get; set; }

        public virtual BS__LOOKUP_VALUE LOOKUP_VALUE { get; set; }
    }
}
