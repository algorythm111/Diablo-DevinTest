using EM.DTO.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkGrantPackageCode : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.GrantPackageCode; } }
        public decimal GRANTPACKAGECODEID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_GrantPackageCode { get; set; }
    }
}
