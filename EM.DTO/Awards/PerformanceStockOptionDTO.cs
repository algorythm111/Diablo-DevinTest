using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class PerformanceStockOptionDTO : StockOptionDTO
    {
        public string PerformanceAwardType { get; set; } // enum
        public string PerformanceTreatmentType { get; set; } // enum
        public decimal MinimumPerformanceFactor { get; set; }
        public decimal MaximumPerformanceFactor { get; set; }
        public string PerformanceSchedule { get; set; }
        public int PerformanceScheduleId { get; set; }
        public decimal TargetSharesGranted { get; set; }
        public decimal SharesScheduledToVest { get; set; }
        public decimal SharesCancelledDueToPerformance { get; set; }
        public decimal IncrementalShares { get; set; }
        public decimal ActualSharesEarned { get; set; }
        public decimal SharesWithheldForTaxes { get; set; }
        public decimal ExercisableSharesVested { get; set; }
        public List<PerformanceCycleSegmentDTO> PerformanceCycleSegments { get; set; }
        public bool LockPerformanceSchedule { get; set; }

        //these properties are only for pnq and is used only for pnq vesting tab under administration -> transaction -> pnq vesting events
        public DateTime? VestDate { get; set; }
        public decimal? PerformanceCancelledShares { get; set; }
        public decimal? PerformanceIncrementalShares { get; set; }

        public PerformanceStockOptionDTO()
        {
            PerformanceCycleSegments = new List<PerformanceCycleSegmentDTO>();
        }
    }
}
