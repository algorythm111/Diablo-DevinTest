using EM.Entities.Documents.Enums;
using EM.Entities.Securities;

namespace EM.Entities.Documents
{
    public class DocumentPackageLinkSecurityIssue : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.SecurityIssue; } }
        public decimal SECURITYISSUEID { get; set; }

        public virtual BS__EMS_SECURITY_ISSUE BS__EMS_SECURITY_ISSUE { get; set; }
    }
}
