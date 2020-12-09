using EM.DTO.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageDistribution : DocumentPackageExtended
    {
        public override PackageType PackageType { get { return PackageType.Distribution; } }
        public string PUBLICTOPARTICIPANTPORTAL { get; set; }
    }
}
