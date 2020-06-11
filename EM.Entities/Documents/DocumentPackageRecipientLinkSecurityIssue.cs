using EM.Entities.Documents.Enums;
using EM.Entities.Securities;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkSecurityIssue : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentRecipientLinkType DocumentRecipientLinkType { get { return DocumentRecipientLinkType.SecurityIssue; } }
        public decimal SECURITYISSUEID { get; set; }

        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
    }
}
