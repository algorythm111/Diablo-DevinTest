using System;

namespace EM.DTO.LongShares
{
    public class TransactionDTO
    {
        public DateTime TransactionDate { get; set; }
        public int FIXOrderId { get; set; }
        public int NumberOfShares { get; set; }
        public string TransactionType { get; set; }
    }
}
