using System;

namespace EM.DTO.LongShares
{
    public class LotDTO
    {
        public string AccountNumber { get; set; }
        public string TickerSymbol { get; set; }
        public decimal NumberOfShares { get; set; }
        public decimal CostBasis { get; set; }
        public int? LotId { get; set; }
        public string UpdateType { get; set; }
        public DateTime TransactionDateTime { get; set; }
    }
}
