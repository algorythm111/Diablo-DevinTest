using System;

namespace EM.DTO.Securities
{
    public class StockExchangeDTO
    {
        public string ExchangeId { get; set; }
        public DateTime MarketOpenTime { get; set; }
        public DateTime MarketCloseTime { get; set; }
        public string MarketTimeZone { get; set; }
        public string XIExchangeId { get; set; }
        public string Name { get; set; }
    }
}
