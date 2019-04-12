using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEmployeeEnrollmentShallow : BaseEntity
    {
        public DateTime AsOfDate { get; set; }
        public int EnrollmentPeriodId { get; set; }
        public int EquityHolderId { get; set; }
        public decimal? FairMarketValueAtGrant { get; set; }
        public DateTime? GrantDate { get; set; }
        public int OfferingPeriodId { get; set; }
        public int? PurchasePeriodId { get; set; }
        public ESPPEnrollmentStatus? Status { get; set; }
        public DateTime? WithrawDate { get; set; }
    }
}
