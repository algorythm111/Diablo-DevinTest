using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class PeerGroupCalcTickerDTO
    {
        public int PeerGroupProfileId { get; set; }
        public int PeerGroupTickerId { get; set; }
        public string TickerSymbol { get; set; }
        public string StockExchange { get; set; }
        public string TickerName { get; set; }
        public decimal? TickerWeightingPercent { get; set; }
        public decimal? PeriodVolatility { get; set; }
        public DateTime? PriceDate { get; set; }
        public decimal WeightedVolatility { get; set; }
    }
}
