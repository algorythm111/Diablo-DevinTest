using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class ProcessPerfAwardFilters
    {
        public PerformanceEventType PerformanceEventType { get; set; }
        public PerformanceAwardType? PerformanceModel { get; set; }
        public decimal? PerformanceFactor { get; set; }
        public List<AwardType> GrantTypes { get; set; }
        public DateTime VestBeginDate { get; set; }
        public DateTime VestEndDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string PerfGrantNumber { get; set; }

        public ProcessPerfAwardFilters()
        {
            GrantTypes = new List<AwardType>();
        }
    }
}
