using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageGrantAcceptance : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.GrantAcceptance; } }
        public decimal? GRANTPACKAGECODEID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_GrantPackageCode { get; set; }
    }
}
