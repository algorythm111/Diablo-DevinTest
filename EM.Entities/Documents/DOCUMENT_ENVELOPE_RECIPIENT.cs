using EM.Entities.CompanyContacts;
using EM.Entities.Documents.Enums;
using EM.Entities.Equityholders;
using EM.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_RECIPIENT
    {
        public decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public decimal RECIPIENTINDEX { get; set; }
        public decimal SIGNORDER { get; set; }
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
        //public decimal DOCUMENTENVELOPERCPTLINKID { get; set; }

        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual DOCUMENT_ENVELOPE_RCPT_LINK DOCUMENT_ENVELOPE_RCPT_LINK { get; set; }
    }
}
