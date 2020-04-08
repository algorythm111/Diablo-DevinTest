using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class TdaQuote
    {
        public string Ticker { get; set; }
        public bool? Delayed { get; set; }
        public double? LastPrice { get; set; }
    }
}
