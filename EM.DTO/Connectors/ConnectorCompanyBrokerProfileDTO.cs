using System;
using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class ConnectorCompanyBrokerProfileDTO
    {
        public int ConnectorId { get; set; }
        public int ConnectorCompanyId { get; set; }
        public bool AutomaticApproval { get; set; }
        public bool OneTimeApproval { get; set; }
        public bool Enabled { get; set; }
        public int? ImportScheduleId { get; set; }
        public string ImportScheduleStart { get; set; }
        public string ImportScheduleEnd { get; set; }
        public int? ExportScheduleId { get; set; }
        public string ExportScheduleStart { get; set; }
        public string ExportScheduleEnd { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookbackMonths { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public string ConnectorClientId { get; set; }
        public bool InImplementation { get; set; }
        public string FileNamePrefix { get; set; }
        public string FileNameCompanyIdentifier { get; set; }
        public string TaxLookupLocation { get; set; } // enum
        public bool EnableRsReleaseLookbackAheadConfiguration { get; set; }
        public bool EnableRsReleaseLookbackAheadExport { get; set; }
        public bool EnableESPP { get; set; }
        public bool EnableIncludeSentRecords { get; set; }
        public string ExportNextAsOfDate { get; set; }
        public bool ExportEmptyFile { get; set; }
        public bool NextWindowApproved { get; set; }
        public List<ConnectorDataFilterDTO> ConnectorDataFilters { get; set; }
        public List<ExportFileDefinitionDTO> ExportFileDefinitions { get; set; }
        public int ExportCount { get; set; }
        public int ImportCount { get; set; }
        public int QueueCount { get; set; }
        public bool UseBankedSharesModel { get; set; }
        public string ConnectorInterfaceType { get; set; }
        public string ConnectorCompanyName { get; set; }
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

        public ConnectorCompanyBrokerProfileDTO()
        {
            ConnectorDataFilters = new List<ConnectorDataFilterDTO>();
            ExportFileDefinitions = new List<ExportFileDefinitionDTO>();
        }
    }
}
