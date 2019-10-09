using System;
using System.Collections.Generic;

namespace EM.BusinessLogic.LongShares
{
    public class Holding
    {
        public int LotID { get; set; }
        public DateTime CreationDate { get; set; }
        public int OriginalShares { get; set; }
        public int SharesSold { get; set; }
        public int SharesActive { get; set; }
        public int SalesPending { get; set; }
        public int DepositsPending { get; set; }
        public int SharesTransferredOut { get; set; }
        public decimal CostBasis { get; set; }
        public List<Transaction> Transactions { get; set; }
    }
}
