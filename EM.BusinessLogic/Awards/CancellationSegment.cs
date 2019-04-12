using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public class CancellationSegment
    {
        public int SegmentNumber { get; set; }
        public decimal Shares { get; set; }
        public DateTime VestDate { get; set; }
        public bool Processed { get; set; }
        public decimal Vested { get; set; }
        public decimal Cancelled { get; set; }
        public decimal Unvested { get; set; }


        public bool Disabled { get; set; }

        public decimal Cancel { get; set; }
        public decimal ContinueToVest { get; set; }
        public CancellationReason? CancellationReason { get; set; }
    }
}