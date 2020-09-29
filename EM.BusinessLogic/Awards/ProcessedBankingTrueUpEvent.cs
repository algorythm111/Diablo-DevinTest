using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.Awards
{
    public class ProcessedBankingTrueUpEvent : BaseEntity
    {
        public int AwardId { get; set; }
        public int EquityholderId { get; set; }
        public string EquityholderCode { get; set; }
        public string Name { get; set; }
        public DateTime? AwardDate { get; set; }
        public string AwardNumber { get; set; }
        public AwardType AwardType { get; set; }
        public DateTime? VestDate { get; set; }
        public int EventTargetShares { get; set; }
        public int FinalPerformanceFactor { get; set; }
        public int CancelledShares { get; set; }
        public int IncrementalShares { get; set; }
        public int TotalShares => EventTargetShares + IncrementalShares - CancelledShares;
        public bool DeleteFlag { get; set; }
    }
}
