using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageDistribution : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.Distribution; } }
        public string NAME { get; set; }
        public string DESCRIPTION { get; set; }
    }
}
