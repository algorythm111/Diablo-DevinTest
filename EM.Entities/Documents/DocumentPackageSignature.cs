using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageSignature : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.Signature; } }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
