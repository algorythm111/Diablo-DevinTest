using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PreclearanceRequestCompany
    {
        public int PreclearanceId { get; set; }
        public int? EquityHolderId { get; set; }
        public string EquityHolderCode { get; set; }
        public string ParticipantName { get; set; }
        public string Title { get; set; }
        public int? GrantId { get; set; }
        public int? LotId { get; set; }
        public string SecurityType { get; set; }
        public decimal? Price { get; set; }
        public decimal? SharesRequested { get; set; }
        public DateTime? PreclearancEndDate { get; set; }
        public string Status { get; set; }
        public decimal? SharesApproved { get; set; }
        public string ApproverComments { get; set; }
        public DateTime? ApprovedEndDate { get; set; }
        public DateTime? CreateDate { get; set; }
    }
}
