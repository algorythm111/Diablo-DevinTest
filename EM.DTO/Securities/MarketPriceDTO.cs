using System;

namespace EM.DTO.Securities
{
    public class MarketPriceDTO
    {
        public DateTime PriceDate { get; set; }
        public decimal DefaultPrice { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        public decimal AveragePrice { get; set; }
        public decimal ClosePrice { get; set; }
        public decimal SpecialPrice { get; set; }
    }
}
