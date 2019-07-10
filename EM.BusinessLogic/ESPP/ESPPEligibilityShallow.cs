using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEligibilityShallow : BaseEntity
    {
        public int CompanyId { get; set; }
        public int? ContributionGroup { get; set; }
        public DateTime? EligibilityDate { get; set; }
        public ESPPEligibilityStatus EligibilityStatus { get; set; }
        public decimal? EnrollmentNumber { get; set; }
        public int? EnrollmentPeriodId { get; set; }
        public string EquityHolderCode { get; set; }
        public int? EquityHolderId { get; set; }
        public int? OfferingPeriodId { get; set; }
    }
}
