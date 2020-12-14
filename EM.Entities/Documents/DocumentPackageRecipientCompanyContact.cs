using EM.DTO.Documents.Enums;
using EM.Entities.CompanyContacts;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientCompanyContact : DOCUMENT_PACKAGE_RECIPIENT
    {
        public override RecipientType RecipientType { get { return RecipientType.CompanyContact; } }
        public decimal COMPANYCONTACTID { get; set; }

        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }
    }
}
