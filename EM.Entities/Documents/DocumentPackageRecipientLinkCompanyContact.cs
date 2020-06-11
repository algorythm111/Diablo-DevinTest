using EM.Entities.CompanyContacts;
using EM.Entities.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Documents
{
    public class DocumentPackageRecipientLinkCompanyContact : DOCUMENT_PKG_RCPT_LINK
    {
        public override DocumentRecipientLinkType DocumentRecipientLinkType { get { return DocumentRecipientLinkType.CompanyContact; } }
        public decimal COMPANYCONTACTID { get; set; }

        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }
    }
}
