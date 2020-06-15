using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class GetLongSharesForEquityHolderResult
    {
        public IList<LongSharesLot> LongShareLots { get; set; }
        public string TickerSymbol { get; set; }
        public decimal? ClosePrice { get; set; }

        public GetLongSharesForEquityHolderResult()
        {
            LongShareLots = new List<LongSharesLot>(0);
        }
    }
}
