using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class UtxLotTransactionRaw
    {
        public decimal LOTID { get; set; }
        public decimal TRANSACTIONID { get; set; }
        public string TRANSACTIONTYPE { get; set; }
        public string STATUS { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal SHARESREQUESTED { get; set; }
        public decimal? SHARESFILLED { get; set; }
        public decimal? SALEPRICE { get; set; }
        public decimal? ORDERID { get; set; }
    }
}
