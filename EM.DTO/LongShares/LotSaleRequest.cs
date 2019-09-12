using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.LongShares
{
    public class LotSaleRequestDto
    {
        public IEnumerable<LotSaleRequest> lotShareSales { get; set; }
    }

    public class LotSaleRequest
    {
        public int lotId { get; set; }
        public decimal numOfShares { get; set; }
    }
}
