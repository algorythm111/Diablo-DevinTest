using EM.Entities.Awards;
using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageLinkGrant : DOCUMENT_PACKAGE_LINK
    {
        public override DocumentPackageLinkType DocumentPackageLinkType { get { return DocumentPackageLinkType.Grant; } }
        public decimal GRANTID { get; set; }

        public virtual BS__EMS_OPTION_GRANT BS__EMS_OPTION_GRANT { get; set; }
    }
}
