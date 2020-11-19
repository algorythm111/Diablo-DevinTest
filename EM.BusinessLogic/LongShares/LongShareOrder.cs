using System;
using System.Collections.Generic;
using EM.BusinessLogic.Transactions.Enums;
using NewRelic.Api.Agent;

namespace EM.BusinessLogic.LongShares
{
    public class LongShareOrder
    {
        public IEnumerable<int> LotIds              { get; set; }
        public DateTime         OrderDate           { get; set; }
        public DateTime?        OrderExpirationDate { get; set; }
        public int              OrderId             { get; set; }
        public OrderStatus      OrderStatus         { get; set; }
        public OrderActionType  OrderType           { get; set; }
        public int              RequestedShares     { get; set; }
        public DateTime?        SaleDate            { get; set; }
        public decimal          SalePrice           { get; set; }
        public int              SharesFilled        { get; set; }
        public IEnumerable<int> TransactionIds      { get; set; }
        public string           FixOrderStatus      { get; set; }
        public bool             CanChangeLimitPrice { get; set; }
        public bool             CanCancelOrder      { get; set; }
        public decimal?         LimitPrice          { get; set; }
        public string           TickerSymbol        { get; set; }

        public int SharesRemainingToBeFilled
        {
            get => OrderStatus == OrderStatus.Cancelled ? 0 : RequestedShares - SharesFilled;
        }

        [Transaction]
        public string GetOrderStatusForDisplay()
        {
            return this.OrderStatus == OrderStatus.Cancelled && this.SharesFilled > 0 ?
                "PARTIALLYCANCELLED" :
                this.OrderStatus.ToString("G").ToUpper();
        }

        [Transaction]
        public string GetOrderTypeForDisplay()
        {
            return OrderType.ToString("G").ToUpper();
        }

        [Transaction]
        public override string ToString()
        {
            return OrderId.ToString();
        }
    }
}