using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class GetPreclearanceStockOptionsForSalePptResponse
    {
        public IEnumerable<PreclearanceGrant> StockOptions { get; set; }
        public string ErrorMessage { get; set; }
    }
}
