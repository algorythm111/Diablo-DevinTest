using System;

namespace EM.DTO.ESPP
{
    public class ESPPEligibilityShallowDTO
    {
        public int CompanyId { get; set; }
        public int? ContributionGroup { get; set; }
        public DateTime? EligibilityDate { get; set; }
        public string EligibilityStatus { get; set; } //enum
        public decimal? EnrollmentNumber { get; set; }
        public int? EnrollmentPeriodId { get; set; }
        public string EquityHolderCode { get; set; }
        public int? EquityHolderId { get; set; }
        public int? OfferingPeriodId { get; set; }
        public int Id { get; set; }
    }
}
