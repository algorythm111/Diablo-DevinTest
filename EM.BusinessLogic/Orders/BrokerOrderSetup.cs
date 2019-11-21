using EM.DTO.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public class BrokerOrderSetup
    {
        public decimal? TickSize { get; set; }
        public string TickSizeError { get; set; }
        public decimal MaxTransactionAmount { get; set; }
        public bool UserDollarForMaxAmount { get; set; }
        public bool LimitOrderEnabled { get; set; }
        public bool GtcOrderEnabled { get; set; }
        public bool TickSizeEnabled { get; set; }
        public decimal CompanyBrokerId { get; set; }
        public bool CanChangeLimitOrder { get; set; }
        public bool SupressFixMessage { get; set; }

        public BrokerOrderSetup()
        { }
    }
}
