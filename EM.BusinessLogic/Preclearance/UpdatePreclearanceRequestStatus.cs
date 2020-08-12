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
        public UpdatePreclearanceRequestStatus()
        {
            PreclearanceRequestIds = new decimal[0];
        }

        public PreclearanceRequestStatus Status { get; set; }
        public decimal[] PreclearanceRequestIds { get; set; }
    }
}
