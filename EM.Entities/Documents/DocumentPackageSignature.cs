using EM.BusinessLogic.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageSignature : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.Signature; } }
    }
}
