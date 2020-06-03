using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class BaseProcessPerfAwardFilters
    {
        public PerformanceAwardType? PerformanceModel { get; set; }
        public decimal? PerformanceFactor { get; set; }
        public DateTime VestBeginDate { get; set; }
        public DateTime VestEndDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PerfGrantNumber { get; set; }
        public bool IsUnsuspended { get; set; }
        public DateTime? GrantDateStart { get; set; }
        public DateTime? GrantDateEnd { get; set; }
    }
}
