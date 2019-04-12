using System;

namespace EM.DTO.CapControls
{
    public class WarrantPlanOwnershipDataDTO
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalInvestorKey { get; set; }
        public string ExternalSecuritySeriesKey { get; set; }
        public int SharesIssued { get; set; }
        public DateTime? IssuedDate { get; set; }
        public string OwnershipId { get; set; }
        public decimal GrantPrice { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? CancelDate { get; set; }
        public DateTime? VestingStartDate { get; set; }
        public int? ExpireDaysAfterTermination { get; set; }
        public string Status { get; set; }
    }
}
