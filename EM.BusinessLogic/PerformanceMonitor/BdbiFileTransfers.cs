using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.PerformanceMonitor
{
    public class BdbiFileTransfers
    {      
        public string transferTypeCode { get; set; }
        public string connectorName { get; set; }
        public string companyName { get; set; }
        public string connectorTypeCode { get; set; }
        public decimal connectorCompanyId { get; set; }
        public decimal connectorTypeId { get; set; }
        public decimal companyId { get; set; }
        public decimal? processingTime { get; set; }
        public DateTime? startTime { get; set; }
        public DateTime? endTime { get; set; }

    }
}
