using EM.DTO.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageGrantAcceptance : DOCUMENT_PACKAGE
    {
        public override PackageType PackageType { get { return PackageType.GrantAcceptance; } }
        public decimal? GRANTPACKAGECODEID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_GrantPackageCode { get; set; }
    }
}
