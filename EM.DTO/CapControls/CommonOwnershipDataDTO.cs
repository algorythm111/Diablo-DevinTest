using System;

namespace EM.DTO.CapControls
{
    public class CommonOwnershipDataDTO
    {
        public string ExternalOwnershipKey { get; set; }
        public string ExternalInvestorKey
        {
            get { return EquityHolderId.ToString(); }
        }
        public decimal EquityHolderId { get; set; }
        public string SecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public int NumberOfShares { get; set; }
        public DateTime? IssueDate { get; set; }
        public string CertificateNumber { get; set; }
        public string LegalName { get; set; }
        public int? PreviousOwnershipKey { get; set; }
        public string ExerciseReleaseId { get; set; }
        public string Status { get; set; }
        public DateTime? CancelDate { get; set; }
    }
}
