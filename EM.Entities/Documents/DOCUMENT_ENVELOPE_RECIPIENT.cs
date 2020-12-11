using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_RECIPIENT
    {
        public decimal DOCUMENTENVELOPERECIPIENTID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public decimal RECIPIENTINDEX { get; set; }
        public decimal SIGNORDER { get; set; }
        public RecipientStatus RecipientStatus { get; set; }
        public RecipientType RecipientType { get; set; }
        public RecipientRole RecipientRole { get; set; }
        public RecipientAuth RecipientAuth { get; set; }
        public string FIRSTNAME { get; set; }
        public string LASTNAME { get; set; }
        public string EMAIL { get; set; }
        public string SMSPHONE { get; set; }
        public string VENDORURL { get; set; }

        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_EVENT> DOCUMENT_ENVELOPE_EVENTS { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RCPT_LINK> DOCUMENT_ENVELOPE_RCPT_LINKS { get; set; }
    }
}
