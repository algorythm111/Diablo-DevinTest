using System;
using EM.BusinessLogic.Integrations.Enums;
using EM.BusinessLogic.Integrations.Validation;
using EM.BusinessLogic.Interfaces;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Integrations
{
    public class IssuerIntegrationTransferStatus : BaseEntity
    {
        public string IntegrationName { get; set; }
        public string ProviderName { get; set; }
        public IntegrationType IntegrationType { get; set; } // enum
        public string DatasetName { get; set; }
        public IntegrationStatus IntegrationStatus { get; set; } // enum
        public DateTime Timestamp { get; set; }
        public string MessageDetail { get; set; }
        public string RunId { get; set; }
        public string Message { get; set; }
        public int ErrorCount { get; set; }

        [Trace]
        public ValidationResult Validate()
        {
            var validator = new IssuerIntegrationTransferStatusValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }
    }
}
