using System;

namespace EM.DTO.Awards
{
    public class VestingScheduleSegmentDTO
    {
        public int SegmentNumber { get; set; }
        public decimal Shares { get; set; }
        public DateTime VestDate { get; set; }
        public string VestFrequency { get; set; } // enum
        public DateTime? DatePerformanceFactorApplied { get; set; }
        public bool Processed { get; set; }
        public decimal CancelledShares { get; set; }
        public decimal RetirementEligibleShares { get; set; }
    }
}
