using System;

namespace EM.DTO.Awards
{
    public class ProcessedBankingEventDTO
    {
        public int Id { get; set; } 
        public int AwardId { get; set; }
        public int EquityholderId { get; set; }
        public string EquityholderCode { get; set; }
        public string Name { get; set; }
        public DateTime? AwardDate { get; set; }
        public string AwardNumber { get; set; }
        public string AwardType { get; set; }
        public DateTime BeginDate { get; set; }
        public DateTime EndDate { get; set; }
        public string MetricName { get; set; }
        public int EventTargetShares { get; set; }
        public int FinalPerformanceFactor { get; set; }
        public int CancelledShares { get; set; }
        public int IncrementalShares { get; set; }
        public int TotalShares { get; set; }
        public bool DeleteFlag { get; set; }
        public string GrantNumberWithPrefixAndSuffix { get; set; }
    }
}