using System;

namespace EM.DTO.Transactions
{
    public class BaseProcessPerfAwardFiltersDTO
    {
        public int PerformanceEventType { get; set; } // enum
        public int? PerformanceModel { get; set; } // enum
        public decimal? PerformanceFactor { get; set; }

        public DateTime? VestBeginDate { get; set; }
        public DateTime? VestEndDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PerfGrantNumber { get; set; }

    }
}
