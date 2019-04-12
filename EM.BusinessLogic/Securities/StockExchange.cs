using System;

namespace EM.BusinessLogic.Securities
{
    public class StockExchange 
    {
        public class PeerGroupTicker
        {
            public int PeerGroupTickerID { get; set; }
            public string TickerSymbol { get; set; }
        }

        public class TickerExchange
        {
            public string TickerSymbol { get; set; }
            public string SecurityName { get; set; }
            public string XIExchangeID { get; set; }
            public string ExchangeName { get; set; }
            public string USAExchange { get; set; }
        }

        public string ExchangeId { get; set; }
        public DateTime MarketOpenTime { get; set; }
        public DateTime MarketCloseTime { get; set; }
        public string MarketTimeZone { get; set; }
        public string XIExchangeId { get; set; }
        public string Name { get; set; }
    }
}
