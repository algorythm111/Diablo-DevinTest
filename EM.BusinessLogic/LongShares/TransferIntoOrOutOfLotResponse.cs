using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class TransferIntoOrOutOfLotResponse
    {
        public List<LotOutstandingShares> LotsOutstandingShares { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetail { get; set; }
    }

    public class LotOutstandingShares
    {
        public int LotId { get; set; }
        public decimal OutstandingShares { get; set; }
    }
}
