using System;

namespace EM.DTO.Reports
{
    public class BatchReportScheduleDTO : BaseDto
    {
        public int Id { get; set; }
        public string ScheduleName { get; set; }
        public string Frequency { get; set; }
        public DateTime ScheduleStart { get; set; }
        public DateTime ScheduleEnd { get; set; }
        public DateTime ReportStartDate { get; set; }
        public DateTime ReportEndDate { get; set; }
        public bool NotifyOnBatchCompletion { get; set; }
        public string NotificationEmail { get; set; }
        public string ScheduleFrequency { get; set; }
        public string ScheduleStatus { get; set; }
        public string ScheduleNextRuntime { get; set; }

        public int ReportBatchId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int CompanyId { get; set; }
        public string Interval { get; set; }
        public DateTime? Runtime { get; set; }
        public string IntervalType { get; set; }
        public string JobRequester { get; set; }
        public bool RunComputeFVFirst { get; set; }
        public int BatchPriority { get; set; }
        public bool PostedFlag { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public string ExternalUserFlag { get; set; }
        public string MQMessageFlag { get; set; }
        public bool NotifyMe { get; set; }
        public string EmailAddress { get; set; }
        public bool IsBatchComplete { get; set; }
        public decimal? PeriodType { get; set; } //fk to ems_job_period_types
        public string PeriodSelection { get; set; }
        public decimal? PeriodCounter { get; set; }
        public string State { get; set; }
        public string FTPFlag { get; set; }
        public int DelayBatchInDays { get; set; }

        public BatchScheduleEventDTO Event { get; set; }
        
        public string DaysOfWeek { get; set; }
    }
}
