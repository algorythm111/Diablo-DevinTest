using EM.DTO.Documents.Enums;
using EM.Entities.CompanyContacts;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Documents;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class CompanyContactDal : ICompanyContactDal
    {
        private readonly IOracleContext _context;

        public CompanyContactDal(IOracleContext context)
        {
            _context = context;
        }

        public Expression<Func<COMPANY_CONTACT, bool>> IsLinkedToPackageEnvelope()
        {
            return x => x.DocumentPackageRecipentCompanyContacts.Any()
                || _context.DOCUMENT_PKG_RCPT_LINKS
                       .OfType<DocumentPackageRecipientLinkCompanyContact>()
                       .Any(l => l.COMPANYCONTACTID == x.ID)
                || _context.DOCUMENT_ENVELOPE_RCPT_LINKS
                       .Where(e => e.DOCUMENT_ENVELOPE_RECIPIENT.RecipientType == RecipientType.CompanyContact)
                       .Any(e => e.ENTITYLINKID == x.ID);
        }
    }
}
