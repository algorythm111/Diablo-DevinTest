using EM.DTO.Documents.Enums;
using System.Collections.Generic;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE
    {
        public decimal DOCUMENTENVELOPEID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTPACKAGEID { get; set; }
        public EnvelopeStatus EnvelopeStatus { get; set; }
        public decimal DOCUMENTPACKAGERELEASEID { get; set; }
        public string VENDORURL { get; set; }

        public virtual DOCUMENT_PACKAGE DOCUMENT_PACKAGE { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_DOCUMENT> DOCUMENT_ENVELOPE_DOCUMENTS { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_EVENT> DOCUMENT_ENVELOPE_EVENTS { get; set; }
        public virtual ICollection<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENTS { get; set; }
        public virtual DOCUMENT_PACKAGE_RELEASE DOCUMENT_PACKAGE_RELEASE { get; set; }
    }
}
