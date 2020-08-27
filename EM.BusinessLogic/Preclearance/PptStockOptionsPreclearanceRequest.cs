using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PptStockOptionsPreclearanceRequest
    {
        public int? PreclearanceId { get; set; }
        public int? GrantId { get; set; }
        public string Status { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public string OptionCode { get; set; }
        public decimal? GrantPrice { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal? ExercisableShares { get; set; }
        public decimal? RequestedShares { get; set; }
        public decimal? ApprovedShares { get; set; }
        public decimal? RemainingShares { get; set; }
        public DateTime? ApprovalEndDate { get; set; }
        public string ApporovalComment { get; set; }
    }
}
