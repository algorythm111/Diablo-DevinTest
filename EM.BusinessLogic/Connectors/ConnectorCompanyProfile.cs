using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Connectors.Validation;
using EM.BusinessLogic.DomainServices;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using FluentValidation.Results;
using NewRelic.Api.Agent;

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
        // End BAML & Schwab fields

        public ConnectorCompanyProfile() : base()
        {
        }

        [Transaction]
        public ValidationResult Validate()
        {
            var validator = new ConnectorCompanyProfileValidator();
            var result = validator.Validate(this);
            IsValid = result.IsValid;
            return result;
        }

        [Transaction]
        public ISaveResult Save(IConnectorRepository repository, int companyId, int userId, ConnectorType connectorType)
        {
            if (IsValid)
            {
                return repository.UpdateConnectorCompanyProfile(companyId, userId, connectorType, this);
            }
            var result = Validate();
            if (result.IsValid)
            {
                return Save(repository, companyId, userId, connectorType);
            }

            return new ResultErrorFactory().GetErrorResult(result);
        }
    }
}
