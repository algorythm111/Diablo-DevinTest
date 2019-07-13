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
        public int OriginalSharesAquired { get; set; }
        public decimal PurchasePrice { get; set; }
        public int SharesSold { get; set; }
        public int SharesAvailable { get; set; }
        public string ShareSource { get; set; }
    }
}
