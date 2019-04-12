using System;
using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class ConnectorCompanyIssuerProfileDTO
    {
        public int ConnectorId { get; set; }
        public int ConnectorCompanyId { get; set; }
        public bool Enabled { get; set; }
        public int? ImportScheduleId { get; set; }
        public string ImportScheduleName { get; set; }
        public string ImportScheduleFrequency { get; set; }
        public string ImportScheduleStart { get; set; }
        public string ImportScheduleEnd { get; set; }
        public int? ExportScheduleId { get; set; }
        public string ExportScheduleName { get; set; }
        public string ExportScheduleFrequency { get; set; }
        public string ExportScheduleStart { get; set; }
        public string ExportScheduleEnd { get; set; }
        public bool InImplementation { get; set; }
        public string TaxLookupLocation { get; set; } // enum
        public bool EnableESPP { get; set; }
        public string ExportNextAsOfDate { get; set; }
        public bool NextWindowApproved { get; set; }
        public List<ConnectorDataFilterDTO> ConnectorDataFilters { get; set; }
        public List<ExportFileDefinitionDTO> ExportFileDefinitions { get; set; }
        public int ExportCount { get; set; }
        public int ImportCount { get; set; }
        public bool EnableExportLookbackAhead { get; set; }
        public bool EnableExportLookbackAheadDuration { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public int ExternalMapCount { get; set; }
        public int QueueCount { get; set; }

        public ConnectorCompanyIssuerProfileDTO()
        {
            ConnectorDataFilters = new List<ConnectorDataFilterDTO>();
            ExportFileDefinitions = new List<ExportFileDefinitionDTO>();
        }
    }
}
