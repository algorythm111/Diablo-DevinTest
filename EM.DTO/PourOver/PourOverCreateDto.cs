using System;

namespace EM.DTO.PourOver
{
    public class PourOverCreateDto
    {
        public DateTime EffectiveDate { get; set; }
        public string PourOverTreatment { get; set; }
        public int ActivityTypeId { get; set; }
        public decimal SourcePlanId { get; set; }
        public decimal TargetPlanId { get; set; }
       
    }
}
