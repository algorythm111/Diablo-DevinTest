using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public class DocumentPackageDistribution : DocumentPackageExtended
    {
        public override PackageType PackageType { get { return PackageType.Distribution; } }
        public string PUBLICTOPARTICIPANTPORTAL { get; set; }
    }
}
