using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class ProcessPreclearanceRequest
    {
        public decimal SharesApproved { get; set; }
        public DateTime ApprovedEndDate { get; set; }
        public string ApproverComment { get; set; }
        public bool IsApproved { get; set; }
    }
}
