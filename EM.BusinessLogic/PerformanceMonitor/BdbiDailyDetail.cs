using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.PerformanceMonitor
{
    public class BdbiDailyDetail
    {
        public decimal? connectorCompanyId { get; set; }
        public decimal? companyId { get; set; }
        public decimal? connectorTypeId { get; set; }
        public string connectorName { get; set; }
        public string companyName { get; set; }
        public decimal? process { get; set; }
        public string connectorTypeCode { get; set; }
        public string transferTypeCode { get; set; }
        public DateTime? timeSegment { get; set; }
        public decimal? processingTime { get; set; }
        public DateTime? startTime { get; set; }
        public DateTime? endTime { get; set; }
    }
}
