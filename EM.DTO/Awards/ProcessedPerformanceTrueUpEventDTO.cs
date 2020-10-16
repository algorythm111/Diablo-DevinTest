using System;

namespace EM.DTO.Awards
{
    public class ProcessedPerformanceTrueUpEventDTO : ProcessedEventDTO
    {        
        public DateTime? VestDate { get; set; }
        public DateTime? TrueUpProcessedDate { get; set; }
    }
}
