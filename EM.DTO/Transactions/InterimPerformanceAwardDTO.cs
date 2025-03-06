using System;

namespace EM.DTO.Transactions
{
    public class InterimPerformanceAwardDTO : InterimAwardDTO
    {
        public int? DeferralId { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? SegmentMetricId { get; set; }
        public string MetricName { get; set; }
        public decimal? EventTargetShares { get; set; }
        public decimal? EventDeuShares { get; set; }
        public decimal? BankedDeusForCycle { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal? CancelledShares { get; set; }
        public decimal? IncrementalShares { get; set; }
        public decimal? DeuEventShares { get; set; }
        public DateTime? DeuEventDate { get; set; }
        public decimal? DeuCancelledShares { get; set; }
        public decimal? DeuIncrementalShares { get; set; }
        public decimal? DeuScheduledToVested { get; set; }
        public decimal? SharesToEarn { get; set; }
        public decimal? DeusToEarn { get; set; }
        public decimal? PerformanceFactor { get; set; }
        public decimal? MarketPriceAtVest { get; set; }
        public string BankingFullyProcessed { get; set; }
        public decimal? ActualPerformanceFactor { get; set; }
        public decimal? FactoredShares { get; set; }
        public decimal? MinPerformanceFactor { get; set; }
        public decimal? MaxPerformanceFactor { get; set; }
    }
}