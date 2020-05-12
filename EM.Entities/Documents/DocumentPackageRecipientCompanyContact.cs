using EM.Entities.CompanyContacts;
using EM.Entities.Documents.Enums;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientCompanyContact : DOCUMENT_PACKAGE_RECIPIENT
    {
        public override DocumentRecipientType DocumentRecipientType { get { return DocumentRecipientType.CompanyContact; } }
        public decimal COMPANYCONTACTID { get; set; }

        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }
    }
}
