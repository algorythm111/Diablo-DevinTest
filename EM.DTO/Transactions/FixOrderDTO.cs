using System;

namespace EM.DTO.Transactions
{
    public class FixOrderDTO
    {
        public int Id { get; set; } // FIXORDERID
        public DateTime? TransactionDate { get; set; }
        public string OrderType { get; set; } // enum
        public decimal? Price { get; set; }
        public string BrokerStatus { get; set; }
        public string StatusMessage { get; set; }
    }
}
