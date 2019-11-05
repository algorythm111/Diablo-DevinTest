using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class DivvyFilledSharesResult
    {
        public List<decimal> NewTransactionIds { get; private set; }
        public List<decimal> SoldLotIds { get; private set; }

        public DivvyFilledSharesResult()
        {
            NewTransactionIds = new List<decimal>();
            SoldLotIds = new List<decimal>();
        }
    }
}
