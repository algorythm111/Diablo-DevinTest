using System;
using System.Collections.Generic;
using EM.BusinessLogic.Integrations;
using EM.BusinessLogic.Connectors.Enums;
using EM.BusinessLogic.Taxes.Enums;

namespace EM.BusinessLogic.Connectors
{
    public class ConnectorCompanyProfileBase
    {
        public ConnectorType ConnectorType { get; set; }
        public ConnectorInterfaceType ConnectorInterfaceType { get; set; }
        public int ConnectorId { get; set; }
        public int ConnectorCompanyId { get; set; }
        public string ConnectorCompanyName { get; set; }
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
        public TaxAddressApplication TaxLookupLocation { get; set; }
        public bool EnableESPP { get; set; }
        public string ExportNextAsOfDate { get; set; }
        public bool NextWindowApproved { get; set; }
        public List<ConnectorDataFilter> ConnectorDataFilters { get; set; }        
        public List<ExportFileDefinition> ExportFileDefinitions { get; set; }
        public int ExportCount { get; set; }
        public int ImportCount { get; set; }
        public int ExternalMapCount { get; set; }
        public int QueueCount { get; set; }

        public ConnectorCompanyProfileBase()
        {
            ConnectorDataFilters = new List<ConnectorDataFilter>();
            ExportFileDefinitions = new List<ExportFileDefinition>();
        }
    }
}
