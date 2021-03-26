namespace EM.Imports.UploadDocuments.DataAccess.Models
{
    public class UploadDocument
    {
        public decimal? AttachmentNumber { get; set; }
        public string CategoryCode { get; set; }
        public string ClientCompanyId { get; set; }
        public decimal? CompanyId { get; set; }
        public byte[] Data { get; set; }
        public decimal? EquityHolderId { get; set; }
        public string FileName { get; set; }
        public decimal FileRecNum { get; set; }
        public string FriendlyName { get; set; }
        public decimal? GrantId { get; set; }
        public string LinkedGrantDate { get; set; }
        public string LinkedGrantNumber { get; set; }
        public string LinkedGrantType { get; set; }
        public string LinkedParticipantId { get; set; }
        public string LinkType { get; set; }
        public decimal? RsAwardId { get; set; }
        public decimal RunLogid { get; set; }
        public string SecondaryCode { get; set; }
    }
}
