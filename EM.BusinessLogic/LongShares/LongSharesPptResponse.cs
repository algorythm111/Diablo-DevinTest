using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class LongSharesPptResponse
    {
        public IEnumerable<LongSharesLotPptDto> LongShares { get; set; }
        public string CompanyTicker { get; set; }
        public double? CurrentMarketPrice { get; set; }
    }
}
