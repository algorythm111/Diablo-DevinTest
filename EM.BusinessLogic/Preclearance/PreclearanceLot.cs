using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceLot
    {
        public int LotId { get; set; }
        public decimal CostBasis { get; set; }
        public DateTime? DateAcquired { get; set; }
        public decimal LongShares { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
        public bool PreClearanceLotExist { get; set; }
    }
}
