using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceRequestsByGrantIdResponse : GetPreclearanceRequestsPptResponse
    {
        public IEnumerable<PreclearanceRequest> PreclearanceRequests { get; set; }
    }
}
