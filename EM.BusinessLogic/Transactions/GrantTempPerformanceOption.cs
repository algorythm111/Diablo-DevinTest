using System;

namespace EM.BusinessLogic.Transactions
{
    public class GrantTempPerformanceOption
    {
        public int? GrantId { get; set; }
        public string OptionTypeCode { get; set; }
        public string EquityhoderName { get; set; }
        public int? EquityholderId { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public int? TargetShares { get; set; }
        public int? PerfScheduleNum { get; set; }
        public string ScheduleName { get; set; }
        public int? TotalIncShares { get; set; }
        public int? TotalCanShares { get; set; }
        public int? PerfScheduleId { get; set; }
    }
}