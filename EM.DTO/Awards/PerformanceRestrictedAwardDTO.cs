using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class PerformanceRestrictedAwardDTO : RestrictedAwardDTO
    {
        public string PerformanceAwardType { get; set; } // enum
        public string PerformanceTreatmentType { get; set; } // enum
        public decimal? MinimumPerformanceFactor { get; set; }
        public decimal? MaximumPerformanceFactor { get; set; }
        public decimal MinimumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        public decimal MaximumPerformanceFactorForCreationOfPerformanceSchedule { get; set; }
        public string PerformanceSchedule { get; set; }
        public decimal TargetSharesGranted { get; set; }
        public decimal SharesScheduledToVest { get; set; }
        public decimal? FinalPerformanceFactor { get; set; }
        public decimal SharesCancelledDueToPerformance { get; set; }
        public decimal IncrementalShares { get; set; }
        public bool IsHybridModel { get; set; }
        public decimal ActualSharesEarned { get; set; }
        public decimal SharesWithheldForTaxes { get; set; }
        public decimal NetSharesIssued { get; set; }
        public int PerformanceScheduleId { get; set; }
        public string MetricName { get; set; }

        public List<PerformanceCycleSegmentDTO> PerformanceCycleSegments { get; set; }
        public bool LockPerformanceSchedule { get; set; }

        public PerformanceRestrictedAwardDTO()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegmentDTO>();
        }
    }
}
