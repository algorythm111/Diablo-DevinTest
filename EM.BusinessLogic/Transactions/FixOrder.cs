using System;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.Transactions
{
    public class FixOrder : BaseEntity
    {
        public DateTime? TransactionDate { get; set; }
        public OrderType OrderType { get; set; }
        public decimal? Price { get; set; }
        public string BrokerStatus { get; set; }
        public string StatusMessage { get; set; }
    }
}
