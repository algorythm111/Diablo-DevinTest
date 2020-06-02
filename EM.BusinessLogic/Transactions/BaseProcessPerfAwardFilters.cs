using System;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Transactions
{
    //TODO: Not decided whether we need this for now keeping it. later i will move it to a new file or delete it.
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
