using System;

namespace EM.DTO.ESPP
{
    public class ESPPEmployeeEnrollmentShallowDTO
    {
        public DateTime AsOfDate { get; set; }
        public int EnrollmentPeriodId { get; set; }
        public int EquityHolderId { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public DateTime? GrantDate { get; set; }
        public int Id { get; set; }
        public int OfferingPeriodId { get; set; }
        public int? PurchasePeriodId { get; set; }
        public string Status { get; set; }//enum
        public DateTime? WithrawDate { get; set; }
    }
}
