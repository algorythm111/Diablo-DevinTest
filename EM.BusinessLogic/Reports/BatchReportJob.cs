using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Workflow.Enums;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Reports
{
    public class BatchReportJob : BaseEntity, IFuncClass
    {
        public int BatchReportId { get; set; }
        public JobPriority JobPriority { get; set; }
        public string JobStatusCode { get; set; }
        public DateTime SubmitTimestamp { get; set; }
        public DateTime? StartTimestamp { get; set; }
        public DateTime? CompleteTimestamp { get; set; }
        public string JobName { get; set; }
        public string JobRequestor { get; set; }
        public int DependencyJobId { get; set; }
        public string ServiceName { get; set; }
        public string MachineName { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            throw new NotImplementedException();
        }
    }
}
