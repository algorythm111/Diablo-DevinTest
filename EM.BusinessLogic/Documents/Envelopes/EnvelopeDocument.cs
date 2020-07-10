namespace EM.BusinessLogic.Documents.Envelopes
{
    public class EnvelopeDocument
    {
        public int Id { get; set; }
        public string ExternalId { get; set; }
        public int EnvelopeId { get; set; }
        public int DocId { get; set; }
        public int DocumentIndex { get; set; }
        public int? SignedDocId { get; set; }
        public int? CertificateDocId { get; set; }
    }
}
