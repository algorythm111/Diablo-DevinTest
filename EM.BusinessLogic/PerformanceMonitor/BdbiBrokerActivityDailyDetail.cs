using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.PerformanceMonitor
{
    public class BdbiBrokerActivityDailyDetail
    {

        public decimal? queueLength { get; set; }
        public DateTime timeSegment { get; set; }
    }
}
