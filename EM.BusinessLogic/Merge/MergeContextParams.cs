using EM.BusinessLogic.Merge.Abstractions;
using System.Collections.Generic;

namespace EM.BusinessLogic.Merge
{
    public class MergeContextParams
    {
        public int? CompanyId { get; set; }
        public int? CompanyContactId { get; set; }
        public int? EquityHolderId { get; set; }
        public int? StockOptionId { get; set; }
        public int? RsAwardId { get; set; }
        public int? ExerciseId { get; set; }
        public int? SecurityTransactionId { get; set; }
        public int? SeedCapitalIssueId { get; set; }
        public int? DocumentPackageId { get; set; }
        public int? DocumentEnvelopeId { get; set; }
        public int? DocumentEnvelopeRecipientId { get; set; }
        public int? PartnerId { get; set; }
        public int? NotificationQueueId { get; set; }

        public List<MergeTag> MergeTags { get; set; } = new List<MergeTag>();
    }
}
