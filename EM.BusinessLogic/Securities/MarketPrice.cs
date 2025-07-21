using System;

namespace EM.BusinessLogic.Securities
{
    public class MarketPrice
    {
        public DateTime PriceDate { get; set; }
        public decimal DefaultPrice { get; set; }
        public decimal HighPrice { get; set; }
        public decimal LowPrice { get; set; }
        private decimal _averagePrice;
        public decimal AveragePrice
        {
            get
            {
                if (LowPrice == 0) return 0;
                _averagePrice = (HighPrice + LowPrice)/2;
                return _averagePrice;
            }
            set { _averagePrice = value; }
        }

        public decimal ClosePrice { get; set; }
        public decimal SpecialPrice { get; set; }
    }
}
