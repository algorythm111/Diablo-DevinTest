using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LotTransactionSummary
    {
        public decimal Sold { get; set; }
        public decimal PendingSale { get; set; }
        public decimal TransferedIntoPartner { get; set; }
        public decimal TransferedOutPartner { get; set; }
    }
}
