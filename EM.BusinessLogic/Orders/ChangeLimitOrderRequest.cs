using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Orders
{
    public class ChangeLimitOrderRequest
    {
        public decimal OrderId { get; set; }
        public decimal NewLimitPrice { get; set; }
    }
}
