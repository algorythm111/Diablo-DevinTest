using EM.DTO.Documents.Enums;
using EM.Entities.CompanyContacts;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkCompanyContact : DOCUMENT_PKG_RCPT_LINK
    {
        public override RecipientLinkType RecipientLinkType { get { return RecipientLinkType.CompanyContact; } }
        public decimal COMPANYCONTACTID { get; set; }

        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }
    }
}
