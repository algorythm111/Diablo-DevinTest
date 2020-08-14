using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Preclearance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Results
{
    public class GetPreclearanceStockOptionsForSaleResult : IGetPreclearanceStockOptionsForSaleResult
    {
        public IEnumerable<PreclearanceGrant> StockOptions { get; set; }
        public string ErrorMessage { get; set; }

        public GetPreclearanceStockOptionsForSaleResult()
        {
            StockOptions = Enumerable.Empty<PreclearanceGrant>();
        }
    }
}
