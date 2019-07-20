using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class DepositRequest
    {
        public decimal DepositID { get; set; }
        public string AccountNumber { get; set; }
        public decimal LotId { get; set; }
        public string TickerSymbol { get; set; }
        public decimal NumberOfShares { get; set; }
        public decimal CostBasis { get; set; }
        public DateTime DateAcquired { get; set; }
        public string ShareSource { get; set; }
        public decimal TaxFundingAmount { get; set; }
        public decimal ExerciseFundingAmount { get; set; }
    }
}
