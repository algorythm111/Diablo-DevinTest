using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceStockOptionsForSalePptResponse : GetPreclearanceRequestsPptResponse
    {
        public IEnumerable<PreclearanceGrant> StockOptions { get; set; }
    }
}
