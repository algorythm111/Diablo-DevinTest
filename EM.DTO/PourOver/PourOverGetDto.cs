using System;

namespace EM.DTO.PourOver
{
    public class PourOverGetDto
    {
        public int Id { get; set; }
        public DateTime EffectiveDate { get; set; }
        public int ActivityTypeId { get; set; }
        public string ActivityType { get; set; }
        public decimal SourcePlanId { get; set; }
        public string SourcePlanName { get; set; }
        public decimal TargetPlanId { get; set; }
        public string TargetPlanName { get; set; }
        public string IsPourOver { get; set; }
    }
}
