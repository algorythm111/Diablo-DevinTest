using EM.BusinessLogic.LongShares.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Transactions
{
    public class LongSharesTransaction
    {
        public decimal transactionid { get; set; }
        public DateTime? transactiondate { get; set; }
        public decimal? lotid { get; set; }
        public decimal? fixorderid { get; set; }
        public LSTransactionType? transactiontype { get; set; }
        public decimal? transactionshares { get; set; }
        public decimal? marketprice { get; set; }
        public string status { get; set; }

    }
}
