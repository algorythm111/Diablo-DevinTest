using EM.Entities.Documents.Enums;
using EM.Entities.Lookups;

namespace EM.Entities.Documents
{
    public class DocumentPackageGrantAcceptance : DOCUMENT_PACKAGE
    {
        public override DocumentPackageType DocumentPackageType { get { return DocumentPackageType.GrantAcceptance; } }
        public string NAME
        {
            get
            {
                return BS__LOOKUP_VALUE_GrantPackageCode?.VALUE;
            }
            set
            {
                if (BS__LOOKUP_VALUE_GrantPackageCode != null)
                {
                    BS__LOOKUP_VALUE_GrantPackageCode.VALUE = value;
                }
            }
        }
        public string DESCRIPTION
        {
            get
            {
                return BS__LOOKUP_VALUE_GrantPackageCode?.DESCRIPTION;
            }
            set
            {
                if (BS__LOOKUP_VALUE_GrantPackageCode != null)
                {
                    BS__LOOKUP_VALUE_GrantPackageCode.DESCRIPTION = value;
                }
            }
        }
        public decimal GRANTPACKAGECODEID { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_GrantPackageCode { get; set; }
    }
}
