using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public class DocumentPackageSecurityCertificate : DocumentPackageExtended
    {
        public override PackageType PackageType { get { return PackageType.SecurityCertificate; } }
    }
}
