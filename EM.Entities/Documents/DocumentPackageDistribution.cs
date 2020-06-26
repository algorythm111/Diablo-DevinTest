using EM.Entities.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public class DocumentPackageDistribution : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.Distribution; } }
        public DateTime EFFECTIVEDATE { get; set; }
        public string PUBLICTOPARTICIPANTPORTAL { get; set; }
    }
}
