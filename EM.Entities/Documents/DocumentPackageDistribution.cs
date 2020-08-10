using EM.BusinessLogic.Documents.Enums;
using System;

namespace EM.Entities.Documents
{
    public class DocumentPackageDistribution : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.Distribution; } }
        public DateTime? EFFECTIVEDATE { get; set; }
        public string PUBLICTOPARTICIPANTPORTAL { get; set; }
    }
}
