using System;

namespace EM.BusinessLogic.PourOver
{
    public class PourOverToCreate
    {
        public DateTime EffectiveDate { get; set; }
        public string IsPourOver { get; set; }
        public int ActivityTypeId { get; set; }
        public decimal SourcePlanId { get; set; }
        public decimal TargetPlanId { get; set; }
        public int SharesTransfered { get; set; }
        public decimal CompanyId { get; set; }
        public DateTime LastModDateTime { get; set; }
        public decimal LastModUserId { get; set; }
    }
}
