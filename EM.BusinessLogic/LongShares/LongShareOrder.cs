using System;
using EM.BusinessLogic.LongShares.Enums;
using EM.BusinessLogic.Transactions.Enums;

namespace EM.BusinessLogic.LongShares
{
    public class LongShareOrder
    {
        public int                 LotId             { get; set; }
        public DateTime            OrderDate         { get; set; }
        public int                 OrderId           { get; set; }
        public OrderStatus         OrderStatus       { get; set; }
        public OrderActionType     OrderType         { get; set; }
        public int                 RequestedShares   { get; set; }
        public DateTime?           SaleDate          { get; set; }
        public decimal             SalePrice         { get; set; }
        public int                 SharesFilled      { get; set; }
        public int                 TransactionId     { get; set; }
        public LSTransactionStatus TransactionStatus { get; set; }
    }
}