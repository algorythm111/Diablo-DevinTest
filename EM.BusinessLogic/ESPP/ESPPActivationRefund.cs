using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPActivationRefund: BaseEntity
    {
        public string Name { get; set; }
        public string EquityholderCode { get; set; }
        public decimal? ResidualAmt { get; set; }
    }
}
