using EM.Entities.Documents.Enums;
using System;
using System.Collections;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public abstract class DOCUMENT_PACKAGE_RECIPIENT
    {
        public decimal DOCUMENTPACKAGERECIPIENTID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public decimal RECIPIENTINDEX { get; set; }
        public decimal SIGNORDER { get; set; }
        public abstract DocumentRecipientType DocumentRecipientType { get; }
        public DocumentRecipientRole DocumentRecipientRole { get; set; }
        public DocumentRecipientAuth DocumentRecipientAuth { get; set; }
        public DateTime LASTMODDATETIME { get; set; }
        public decimal? LASTMODUSERID { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RCPT_LINK> DOCUMENT_ENVELOPE_RCPT_LINKS { get; set; }
    }
}
