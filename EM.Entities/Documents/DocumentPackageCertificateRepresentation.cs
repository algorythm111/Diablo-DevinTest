using EM.DTO.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageCertificateRepresentation : DocumentPackageExtended
    {
        public override PackageType PackageType { get { return PackageType.CertificateRepresentation; } }
    }
}
