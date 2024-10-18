using System;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Connectors.Validation;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Connectors
{
    public class TransferJob : BaseEntity
    {
        public DateTime? ScheduleTime { get; set; }
        public string FileType { get; set; }
        public string FileTypeDiplayName { get; set; }
        public TransferType TransferType { get; set; } 
        public TransferStatus Status { get; set; }
        public int Retries { get; set; }
        public DateTime? LastAttemptedTime { get; set; }
        public string Message { get; set; }  
        public bool HasErrors { get; set; }
        public int RunId { get; set; }
        public int ConnectorCompanyFileId { get; set; }
        public int ConnectorFileId { get; set; }
        public bool IsApproved { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new TransferJobValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
