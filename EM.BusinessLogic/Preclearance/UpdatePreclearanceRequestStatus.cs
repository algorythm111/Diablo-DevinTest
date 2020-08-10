using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Preclearance.Enums;

namespace EM.BusinessLogic.Preclearance
{
    public class UpdatePreclearanceRequestStatus
    {
        public decimal PreclearanceRequestId { get; set; }
        public PreclearanceRequestStatus Status { get; set; }
    }
}
