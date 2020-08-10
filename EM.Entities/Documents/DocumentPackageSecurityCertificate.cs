using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public class DocumentPackageCertificateRepresentation : DocumentPackageExtended
    {
        public override PackageType PackageType { get { return PackageType.CertificateRepresentation; } }
    }
}
