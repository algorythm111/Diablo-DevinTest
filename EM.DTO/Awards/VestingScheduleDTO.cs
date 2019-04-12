using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class VestingScheduleDTO
    {
        public int Id { get; set; }
        public int AwardId { get; set; }
        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public DateTime VestingStart { get; set; }
        public decimal Shares { get; set; }
        public bool IsOriginal { get; set; }
        public bool IsGAAPModified { get; set; }
        public bool IsISONonComplicance { get; set; }
        public bool IsAwardLocked { get; set; }
        public bool IsPerformanceStockOptionsLocked { get; set; }
        public bool LockAll { get; set; }
        public string GrantType { get; set; }
        public List<VestingScheduleSegmentDTO> VestingSegments { get; set; }

        public VestingScheduleDTO()
        {
            VestingSegments = new List<VestingScheduleSegmentDTO>();
        }
    }
}
