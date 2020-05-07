using EM.Entities.Documents.Enums;
using EM.Entities.Securities;

namespace EM.Entities.Documents
{
    public class DocumentPackageLinkSeedCapitalIssue : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.SeedCapitalIssue; } }
        public decimal SEEDCAPITALISSUANCEID { get; set; }

        public virtual EMS_SEEDCAPITAL_SECURITY_ISSUE EMS_SEEDCAPITAL_SECURITY_ISSUE { get; set; }
    }
}
