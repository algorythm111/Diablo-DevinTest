using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Workflow.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Workflow
{
    public class ImportRunLog : BaseEntity
    {
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string FileName { get; set; }
        public string Source { get; set; }
        public int RecordsReadFromFile { get; set; }
        public int LoadingErrors { get; set; }
        public int RecordsProcessed { get; set; }
        public int RecordsUploaded { get; set; }
        public int RecordsRejected { get; set; }
        public int TotalErrors { get; set; }
        public string ErrorTypes { get; set; }
        public TimeSpan Duration => EndTime?.Subtract(StartTime ?? EndTime.Value) ?? new TimeSpan();


        [Trace]
        public ValidationResult Validate()
        {
            var validator = new ImportRunLogValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
