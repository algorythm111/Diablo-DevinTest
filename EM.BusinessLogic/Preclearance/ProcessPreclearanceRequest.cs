using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class ProcessPreclearanceRequest
    {
        public int PreclearanceRequestId { get; set; }
        public decimal SharesApproved { get; set; }
        public DateTime ApprovedEndDate { get; set; }
        public string ApproverComment { get; set; }
    }
}
