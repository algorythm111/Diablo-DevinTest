using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Preclearance.Enums;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceRequest
    {
        public decimal? PreclearanceId { get; set; }
        public PreclearanceRequestStatus Status { get; set; }
        public decimal? RequestedShares { get; set; }
        public decimal? ApprovedShares { get; set; }
        public decimal? RemainingShares { get; set; }
        public DateTime? ApprovalEndDate { get; set; }
        public string ApprovalComment { get; set; }
        public decimal? GrantId { get; set; }
        public decimal? EquityholderId { get; set; }
        public decimal? LotId { get; set; }
        public DateTime? TransactByDate { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? PreclearanceEndDate { get; set; }
    }
}
