using System;

namespace EM.DTO.Transactions
{
    public class AwardTempRsuDeferralDTO
    {
        public int? RsuDeferralId { get; set; }
        public int? RsAwardId { get; set; }
        public DateTime? DateCreated { get; set; }
        public int? SharesDeferred { get; set; }
        public DateTime? DeferredDate { get; set; }
        public int? SecurityIssueId { get; set; }
        public int? DesharesDeferred { get; set; }

    }
}