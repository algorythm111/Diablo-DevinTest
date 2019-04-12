using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.PerformanceMonitor
{
    public class BdbiCacheLoads
    {
        public string connectorId { get; set; }
        public string companyId { get; set; }
        public string connectorName { get; set; }
        public string companyName { get; set; }
        public string tableName { get; set; }
        public DateTime? loadCompleteTime { get; set; }
        public DateTime loadStartTime { get; set; }
        public decimal? loadTime { get; set; }
    }
}
