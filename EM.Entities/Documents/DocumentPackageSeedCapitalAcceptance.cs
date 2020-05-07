using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageSeedCapitalAcceptance : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.SeedCapitalAcceptance; } }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
