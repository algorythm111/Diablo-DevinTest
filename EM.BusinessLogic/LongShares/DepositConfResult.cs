using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class DepositConfResult
    {
        public int DepositID { get; set; }
        public int LotId { get; set; }
        public int Result { get; set; }
        public List<int> ResultDetail { get; set; }
    }
}
