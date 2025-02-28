using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class PerformanceCycleSegmentDTO
    {
        public int CycleNumber { get; set; }
        public DateTime CycleBeginDate { get; set; }
        public DateTime CycleEndDate { get; set; }
        public DateTime? VestDate { get; set; }
        public TimeSpan CycleLength { get; set; }
        public decimal PercentSharesGranted { get; set; }
        public decimal CycleTargetShares { get; set; }
        public decimal ManualCancelledShares { get; set; }
        public decimal AdjustedTargetShares { get; set; }
        public decimal CycleSharesCancelled { get; set; }
        public decimal CycleIncrementalShares { get; set; }
        public decimal BankedSharesForCycle { get; set; }
        public decimal DEUCycleTargetShares { get; set; }
        public decimal DEUManualCancelledShares { get; set; }
        public decimal DEUAdjustedTargetShares { get; set; }
        public decimal DEUCycleSharesCancelled { get; set; }
        public decimal DEUCycleIncrementalShares { get; set; }
        public decimal? PostPerfDEUCycleTargetShares { get; set; }
        public decimal? PostPerfDEUCycleSharesCancelled { get; set; }
        public decimal? PostPerfDEUCycleIncrementalShares { get; set; }
        public decimal? PostPerfDEUBankedSharesForCycle { get; set; }
        public decimal? PostPerfDEUAdjustedTargetShares { get; set; }
        public decimal DEUBankedSharesForCycle { get; set; }
        public decimal PerformanceScheduleId { get; set; }        
        public List<PerformanceMetricSegmentDTO> PerformanceMetricSegments { get; set; }
        public string Unit { get; set; }
        public int Time { get; set; }
        public DateTime? AccountingEffectiveDate { get; set; }

        public PerformanceCycleSegmentDTO()
        {
            PerformanceMetricSegments = new List<PerformanceMetricSegmentDTO>();
        }
    }
}
