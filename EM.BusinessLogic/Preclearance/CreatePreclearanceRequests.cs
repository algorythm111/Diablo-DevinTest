using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class CreatePreclearanceRequests
    {
        public CreatePreclearanceRequests()
        {
            PreclearanceRequests = new CreatePreclearanceRequest[0];
        }

        public DateTime PreclearanceEndDate { get; set; }
        public CreatePreclearanceRequest[] PreclearanceRequests { get; set; }
    }
}
