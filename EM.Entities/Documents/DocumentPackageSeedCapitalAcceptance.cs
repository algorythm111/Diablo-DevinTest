using EM.DTO.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageSeedCapitalAcceptance : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.SeedCapitalAcceptance; } }
    }
}
