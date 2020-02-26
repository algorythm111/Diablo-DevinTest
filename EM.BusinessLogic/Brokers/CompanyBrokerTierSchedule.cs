using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Brokers
{
    public class CompanyBrokerTierSchedule
    {
        public int CompanyBrokerId { get; set; }
        public int TierTypeId { get; set; }
        public int TierScheduleId { get; set; }
        public decimal TierLBound { get; set; }
        public decimal TierUBound { get; set; }
        public decimal? Cost { get; set; }
    }
}
