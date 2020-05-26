using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageSecurityCertificate : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.SecurityCertificate; } }
    }
}
