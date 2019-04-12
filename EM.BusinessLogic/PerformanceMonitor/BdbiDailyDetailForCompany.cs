using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.PerformanceMonitor
{
    public class BdbiDailyDetailForCompanies
    {
        public DateTime timeSegment { get; set; }
        public string companyName { get; set; }
        public decimal? queueLength { get; set; }
        
    }
}
