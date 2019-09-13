using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class LongShare
    {
        public int LotId { get; set; }
        public DateTime AcquireDate { get; set; }
        public decimal? OriginalSharesAquired { get; set; }
        public decimal? PurchasePrice { get; set; }
        public decimal? SharesSold { get; set; }
        public decimal? SharesAvailable { get; set; }
        public string ShareSource { get; set; }
    }
}
