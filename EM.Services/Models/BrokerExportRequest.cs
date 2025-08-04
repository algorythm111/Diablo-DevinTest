using System;
using System.Collections.Generic;

namespace EM.Services.Models
{
    public class BrokerExportRequest
    {
        public BrokerExportRequest()
        {
            this.ManualExportFileIds = new List<int>();
        }

        public int ConnectorId { get; set; }
        public int BrokerId { get; set; }
        public string ExportType { get; set; }
        public DateTime AsOfDate { get; set; }
        public bool IncludePrevious { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsDelta { get; set; }
        public bool IncludeFilters { get; set; }
        public List<int> ManualExportFileIds { get; set; }
        public bool EsppFile { get; set; }
        public int SelectedFileTypeId { get; set; }
    }
}
