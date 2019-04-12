using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.ESPP.Enums;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPSimplePlan : BaseEntity
    {
        public int PlanId { get; set; }
        public string PlanName { get; set; }
        public int PlanNumber { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? OfferingPeriodDurationMonths { get; set; }
        public string OfferingPeriodUnits { get; set; }
        public ESPPPurchasePriceBasis? EsppPurchasePriceBasis { get; set; }
        public ESPPPlanPostPurchaseResidualHandling? FractionRefund { get; set; }
        public ESPPPlanPostPurchaseResidualHandling? OverlimitRefund { get; set; }
    }
}
