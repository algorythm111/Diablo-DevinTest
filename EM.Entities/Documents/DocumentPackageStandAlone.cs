using EM.DTO.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageStandAlone : DocumentPackageExtended
    {
        public override PackageType PackageType { get; } = PackageType.StandAlone;
    }
}
