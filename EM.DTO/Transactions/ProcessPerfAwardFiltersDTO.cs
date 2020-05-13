using System;
using System.Collections.Generic;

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
    public class ProcessPerfAwardFiltersDTO : BaseProcessPerfAwardFiltersDTO
    {
        public List<string> GrantTypes { get; set; } // enum

        public ProcessPerfAwardFiltersDTO()
        {
            GrantTypes = new List<string>();
        }
    }
    public class ProcessPiuAwardFiltersDTO : BaseProcessPerfAwardFiltersDTO
    {

    }
}
