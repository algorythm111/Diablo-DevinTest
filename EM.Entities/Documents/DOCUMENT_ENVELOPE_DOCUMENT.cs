using EM.Entities.Equityholders;

namespace EM.Entities.Documents
{
    public partial class DOCUMENT_ENVELOPE_DOCUMENT
    {
        public decimal DOCUMENTENVELOPEDOCUMENTID { get; set; }
        public string EXTERNALID { get; set; }
        public decimal DOCUMENTENVELOPEID { get; set; }
        public decimal DOCID { get; set; }
        public decimal DOCUMENTINDEX { get; set; }
        public decimal? SIGNEDDOCID { get; set; }
        public decimal? CERTIFICATEDOCID { get; set; }

        public virtual DOCUMENT_ENVELOPE DOCUMENT_ENVELOPE { get; set; }
        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT { get; set; }
        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT_Signed { get; set; }
        public virtual EMS_PARTICIPANT_DOCUMENT EMS_PARTICIPANT_DOCUMENT_Certificate { get; set; }
    }
}
