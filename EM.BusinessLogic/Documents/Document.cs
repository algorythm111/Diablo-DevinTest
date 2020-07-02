namespace EM.BusinessLogic.Documents
{
    public class Document
    {
        public int? ContentLength { get; set; }
        public string ContentType { get; set; }
        public byte[] Data { get; set; }
        public string Description { get; set; }
        public decimal? DocId { get; set; }
        public string FileName { get; set; }
        public decimal? Id { get; set; }
        public string Name { get; set; }
        public ushort DocumentIndex { get; set; }
        public bool UseMergeTags { get; set; }
        public decimal CategoryId { get; set; }
    }
}
