using System;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Reports.Validation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Reports
{
    public class BatchReportSchedule : BaseEntity
    {
        public string ScheduleName { get; set; }
        public ScheduleFrequency Frequency { get; set; }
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
        public Interval Interval { get; set; }
        public DateTime? Runtime { get; set; }
        public string IntervalType { get; set; }
        public string JobRequester { get; set; }
        public bool RunComputeFVFirst { get; set; }
        public int BatchPriority { get; set; }
        public bool PostedFlag { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? LastModDateTime { get; set; }
        public int LastModUserId { get; set; }
        public ExternalUserFlag ExternalUserFlag { get; set; }
        public string MQMessageFlag { get; set; }
        public bool NotifyMe { get; set; }
        public string EmailAddress { get; set; }
        public bool IsBatchComplete { get; set; }
        public decimal? PeriodType { get; set; } //fk to ems_job_period_types
        public string PeriodSelection => (PeriodType > 0 && PeriodType < 12) ?  "Period" : PeriodType == 12 ? "Days" : PeriodType == 13 ? "Weeks" : PeriodType == 14 ? "Months" : PeriodType == 15 ? "All" : "";

        public decimal? PeriodCounter { get; set; }
        public State State { get; set; }
        public FtpFlag FTPFlag { get; set; }
        public int DelayBatchInDays { get; set; }

        public BatchScheduleEvent Event { get; set; }

        public string DaysOfWeek { get; set; }

        [Trace]
        public ISaveResult Save(IReportRepository reportRepository, int companyId, int userId, int roleId, int batchReportId)
        {
            var validator = new BatchReportScheduleValidator();
            var validation = validator.Validate(this);
            if (validation.IsValid)
            {
                return reportRepository.SaveBatchReportSchedule(companyId, userId, roleId, batchReportId, this);
            }

            var errFac = new ResultErrorFactory();
            return errFac.GetErrorResult(validation);
        }

    }
}
