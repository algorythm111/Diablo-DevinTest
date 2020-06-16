using EM.Entities.Documents.Enums;
using EM.Entities.Securities;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkSecurity : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentRecipientLinkType DocumentRecipientLinkType { get { return DocumentRecipientLinkType.Security; } }
        public decimal SECURITYID { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }
    }
}
