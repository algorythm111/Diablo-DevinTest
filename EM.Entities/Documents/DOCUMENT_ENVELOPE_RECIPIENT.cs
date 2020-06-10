using EM.Entities.CompanyContacts;
using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using System;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_RECIPIENT
    {
        public decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public decimal ORDINAL { get; set; }
        public DocumentEnvelopeRecipientStatus DocumentEnvelopeRecipientStatus { get; set; }
        public DateTime STATUSLASTMODDATETIME { get; set; }
        public DocumentRecipientType DocumentRecipientType { get; set; }
        public DocumentRecipientRole DocumentRecipientRole { get; set; }
        public DocumentRecipientAuth DocumentRecipientAuth { get; set; }
        //public DocumentRecipientDynamicType? DocumentRecipientDynamicType { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string EMAIL { get; set; }
        public string SMSPHONE { get; set; }
        public decimal? EQUITYHOLDERID { get; set; }
        public decimal? COMPANYCONTACTID { get; set; }
        public decimal? DISTRIBUTIONGROUPID { get; set; }
        public decimal? DOCUMENTPKGRCPTLINKID { get; set; }

        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }
        public virtual COMPANY_CONTACT COMPANY_CONTACT { get; set; }
        public virtual DOCUMENT_PKG_RCPT_LINK DOCUMENT_PKG_RCPT_LINK { get; set; }
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE_DistributionGroup { get; set; }

    }
}
