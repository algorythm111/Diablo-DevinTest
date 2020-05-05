using EM.Entities.Documents.Enums;
using System;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE
    {
        public decimal DOCUMENTENVELOPEID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public DateTime CREATED { get; set; }
        public DocumentEnvelopeStatus DOCUMENTENVELOPESTATUSID { get; set; }
        public DateTime STATUSLASTMODDATETIME { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_DOCUMENT> DOCUMENT_ENVELOPE_DOCUMENT { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENT { get; set; }
    }
}
