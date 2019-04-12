using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Reports
{
    public class BatchScheduleEvent : BaseEntity
    {
        public int FrequencyType { get; set; }
        public decimal? DayOfMonth { get; set; }
        public decimal? DayOfQuarter { get; set; }
        public DateTime? SRunTime { get; set; }
        public bool StartRunTimeSpecified { get; set; }
        public DateTime LRunTime { get; set; }
        public bool LastRunTimeSpecified { get; set; }
        public DateTime NRunTime { get; set; }
        public bool NextRunTimeSpecified { get; set; }
        public DateTime? FRunTime { get; set; }
        public bool FinalRunTimeSpecified { get; set; }
        
        public string WeekDays { get; set; }
        public DateTime LastRuntimeModDateTime { get; set; }
    }
}
