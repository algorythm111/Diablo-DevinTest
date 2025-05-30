using System;

namespace EM.DTO.PourOver
{
    public class PourOverBase
    {
        public DateTime EffectiveDate { get; set; }
        public int ActivityTypeId { get; set; }
        public decimal SourcePlanId { get; set; }
        public decimal TargetPlanId { get; set; }
        public string PourOverTreatment { get; set; }
    }
}
