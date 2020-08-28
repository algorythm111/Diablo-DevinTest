using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceSharesForSalePptResponse : GetPreclearanceRequestsPptResponse
    {
        public IEnumerable<PreclearanceLot> Shares { get; set; }
    }
}
