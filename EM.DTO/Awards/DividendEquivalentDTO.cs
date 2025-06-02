using System;

namespace EM.DTO.Awards
{
    public class DividendEquivalentDTO
    {
        public int Id { get; set; }
        public int AwardId { get; set; }
        public int SequenceNumber { get; set; }
        public DateTime RecordDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string PayoutType { get; set; } // enum
        public decimal PaymentRate { get; set; }
        public decimal UnvestedAwardSharesOnRecordDate { get; set; }
        public decimal CashValue { get; set; }
        public decimal FairMarketValue { get; set; }
        public decimal SharesAwarded { get; set; }
        public decimal SharesCancelled { get; set; }
        public decimal? ResidualAmount { get; set; }
        public decimal? AccumulatedResidualAmount { get; set; }
    }
}
