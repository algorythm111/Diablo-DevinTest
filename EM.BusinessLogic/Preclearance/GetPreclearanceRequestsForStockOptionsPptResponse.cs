using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceRequestsForStockOptionsPptResponse
    {
        public IEnumerable<PptStockOptionsPreclearanceRequest> Requests { get; set; }
        public string ErrorMessage { get; set; }
    }
}
