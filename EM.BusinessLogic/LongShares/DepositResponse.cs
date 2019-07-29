using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class DepositResponse
    {
        public string AccountNumber { get; set; }
        public int LotId { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetails { get; set; }

    }
}
