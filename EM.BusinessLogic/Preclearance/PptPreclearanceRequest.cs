using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PptPreclearanceRequest
    {
        public int? PreclearanceId { get; set; }
        public string Status { get; set; }
        public decimal? RequestedShares { get; set; }
        public DateTime? RequestedEndDate { get; set; }
        public decimal? ApprovedShares { get; set; }
        public decimal? RemainingShares { get; set; }
        public DateTime? ApprovalEndDate { get; set; }
        public string ApprovalComment { get; set; }
    }
}
