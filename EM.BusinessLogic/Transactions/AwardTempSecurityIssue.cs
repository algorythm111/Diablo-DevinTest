using System;

namespace EM.BusinessLogic.Transactions
{
    public class AwardTempSecurityIssue
    {
        public int? RsAwardId { get; set; }
        public int? EquityholderId { get; set; }
        public int? NumberOfShares { get; set; }
        public DateTime? IssueDate { get; set; }
        public int? SecurityIssueId { get; set; }
    }
}