using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Connectors.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation.Results;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyProfile : ConnectorCompanyProfileBase
    {
        public bool AutomaticApproval { get; set; }
        public bool OneTimeApproval { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public string ConnectorClientId { get; set; }
        public string FileNamePrefix { get; set; }
        public string FileNameCompanyIdentifier { get; set; }
        public bool EnableRsReleaseLookbackAheadConfiguration { get; set; }
        public bool EnableRsReleaseLookbackAheadExport { get; set; }
        public bool EnableIncludeSentRecords { get; set; }
        public bool UseBankedSharesModel { get; set; }
        public bool ExportEmptyFile { get; set; }
        public bool EnableExportLookbackAhead { get; set; }
        public bool EnableExportLookbackAheadDuration { get; set; }
        public bool ShowExportEmptyFileField { get; set; }
        public bool ShowUseBankSharesModelField { get; set; }
        public bool ShowExportFileNamePrefixField { get; set; }
        public bool ShowEnableDisableExportsModal { get; set; }
        public bool EnableDeltaExport { get; set; }
        public bool EnableEsppNGIntegrationsPage { get; set; }
        public bool ShowIncludeFilters { get; set; }
        public bool HideIncludePreviouslySentRecords { get; set; }
        public string ConnectorClientCompanyId { get; set; }

        // Start BAML & Schwab fields
        public string UDBIDescription { get; set; }
        public string ReleaseStartDate { get; set; }
        public string ReleaseEndDate { get; set; }
        public string FileDestination { get; set; }
        public string ApprovalDateTime { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedFlag { get; set; }
        public string LastRunDate { get; set; }
        public string BofALEPNumber { get; set; }
        public string BrokerImportFileName { get; set; }
        public bool? ProcessInboundReleases { get; set; }
        // End BAML & Schwab fields

        public ConnectorCompanyProfile() : base()
        {
        }

        [Trace]
        public ValidationResult Validate(IConnectorValidationRepository connectorValidationRepository, int companyId)
        {
            var validator = new ConnectorCompanyProfileValidator(connectorValidationRepository, companyId);
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Trace]
        public ISaveResult Save(
            IConnectorRepository repository,
            IConnectorValidationRepository connectorValidationRepository,
            int companyId,
            int userId,
            ConnectorType connectorType)
        {
            if (IsValid)
            {
                return repository.UpdateConnectorCompanyProfile(companyId, userId, connectorType, this);
            }
            var result = Validate(connectorValidationRepository, companyId);
            if (result.IsValid)
            {
                return Save(repository, connectorValidationRepository, companyId, userId, connectorType);
            }

            return new ResultErrorFactory().GetErrorResult(result);
        }
    }
}
