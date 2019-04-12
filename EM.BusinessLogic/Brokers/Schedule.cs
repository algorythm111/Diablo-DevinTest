using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Brokers
{
    public class Schedule : BaseEntity
    {
        public Schedule()
        {
        }

        public string ScheduleName { get; set; }
        public string Description { get; set; }
        public int CompanyId { get; set; }
        public string ScheduleCode { get; set; }
        public string ScheduleSubCode { get; set; }
        public string RepeatValueCode { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int LookBackDays { get; set; }
        public bool ExcludeHolidays { get; set; }
    }
}