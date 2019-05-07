using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class BasicVestingSegmentDTO
    {
        public int Id { get; set; }
        public int SegmentNumber { get; set; }
        public DateTime VestDate { get; set; }
        public DateTime? DatePerformanceFactorApplied { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
