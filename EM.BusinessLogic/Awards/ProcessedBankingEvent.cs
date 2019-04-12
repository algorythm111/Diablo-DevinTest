using System;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public class ProcessedBankingEvent : BaseEntity
    {
        public int AwardId { get; set; }
        public int EquityholderId { get; set; }
        public string EquityholderCode { get; set; }
        public string Name { get; set; }
        public DateTime? AwardDate { get; set; }
        public string AwardNumber { get; set; }
        public AwardType AwardType { get; set; }
        public DateTime? BeginDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string MetricName { get; set; }
        public int EventTargetShares { get; set; }
        public int FinalPerformanceFactor { get; set; }
        public int CancelledShares { get; set; }
        public int IncrementalShares { get; set; }
        public int TotalShares => EventTargetShares + IncrementalShares - CancelledShares;
        public bool DeleteFlag { get; set; }
        public string GrantNumberWithPrefixAndSuffix { get; set; }
    }
}