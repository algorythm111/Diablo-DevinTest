using System;
using EM.BusinessLogic.LongShares.Enums;

namespace EM.BusinessLogic.LongShares
{
    public class Transaction
    {
        public DateTime TransactionDate { get; set; }
        public int FIXOrderId { get; set; }
        public int NumberOfShares { get; set; }
        public string TransactionType { get; set; }
    }
}
