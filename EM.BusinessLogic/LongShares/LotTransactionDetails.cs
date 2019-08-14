using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LotTransactionDetails
    {
        public int SaleId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public decimal? Shares { get; set; }
        public DateTime? DateExecuted { get; set; }
        public decimal? SalePrice { get; set; }
        public string SaleStatus { get; set; }
    }
}
