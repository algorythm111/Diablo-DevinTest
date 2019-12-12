using System;
using System.Collections.Generic;

namespace EM.DTO.LongShares
{
    public class LongShareOrderDto
    {
        public IEnumerable<int> LotIds                    { get; set; }
        public DateTime         OrderDate                 { get; set; }
        public DateTime         OrderExpirationDate       { get; set; }
        public int              OrderId                   { get; set; }
        public string           OrderStatus               { get; set; }
        public string           OrderType                 { get; set; }
        public int              RequestedShares           { get; set; }
        public DateTime?        SaleDate                  { get; set; }
        public decimal          SalePrice                 { get; set; }
        public int              SharesFilled              { get; set; }
        public int              SharesRemainingToBeFilled { get; set; }
        public IEnumerable<int> TransactionIds            { get; set; }
        public bool             CanChangeLimitPrice       { get; set; }
        public bool             CanCancelOrder            { get; set; }
        public decimal?         LimitPrice                { get; set; }
        public string           TickerSymbol              { get; set; }
    }
}