using System;
using System.Collections.Generic;

namespace EM.DTO.Connectors
{
    public class ConnectorCompanyProfileDTO
    {
        public int ConnectorId { get; set; }
        public int ConnectorCompanyId { get; set; }
        public bool AutomaticApproval { get; set; }
        public bool Enabled { get; set; }
        public int? ImportScheduleId { get; set; }
        public string ImportScheduleStart { get; set; }
        public string ImportScheduleEnd { get; set; }
        public int? ExportScheduleId { get; set; }
        public string ExportScheduleStart { get; set; }
        public string ExportScheduleEnd { get; set; }
        public int? ReleaseLookbackDays { get; set; }
        public int? ReleaseLookForwardDays { get; set; }
        public string ConnectorClientId { get; set; }
        public bool InImplementation { get; set; }
        public string FileNamePrefix { get; set; }
        public string TaxLookupLocation { get; set; } // enum
        public bool EnableRsReleaseLookbackAheadConfiguration { get; set; }
        public bool EnableRsReleaseLookbackAheadExport { get; set; }
        public bool EnableESPP { get; set; }
        public bool EnableIncludeSentRecords { get; set; }
        public string ExportNextAsOfDate { get; set; }
        public bool NextWindowApproved { get; set; }
        public string BofALEPNumber { get; set; }
        public List<ConnectorDataFilterDTO> ConnectorDataFilters { get; set; }
        public List<ExportFileDefinitionDTO> ExportFileDefinitions { get; set; }

        public ConnectorCompanyProfileDTO()
        {
            ConnectorDataFilters = new List<ConnectorDataFilterDTO>();
            ExportFileDefinitions = new List<ExportFileDefinitionDTO>();
        }
    }
}
