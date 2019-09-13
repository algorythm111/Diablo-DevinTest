using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class LongShareDTO
    {
        public DateTime AcquireDate { get; set; }
        public decimal? OriginalSharesAquired { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SharesSold { get; set; }
        public decimal? SharesAvailable { get; set; }
        public string ShareSource { get; set; }

    }
}
