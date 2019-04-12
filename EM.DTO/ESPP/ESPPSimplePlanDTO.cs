using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.ESPP
{
    public class ESPPSimplePlanDTO
    {
        public int Id { get; set; }
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public int PlanNumber { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public string EsppPurchasePriceBasis { get; set; } //enum
        public string FractionRefund { get; set; } //enum
        public string OverlimitRefund { get; set; } //enum
    }
}
