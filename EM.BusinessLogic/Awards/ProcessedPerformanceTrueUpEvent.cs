using System;

namespace EM.BusinessLogic.Awards
{
    public class ProcessedPerformanceTrueUpEvent : ProcessedEvent
    {        
        public DateTime? VestDate { get; set; }
        public DateTime? TrueUpProcessedDate { get; set; }
    }
}
