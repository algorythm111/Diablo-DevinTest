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
        public int OriginalSharesAquired { get; set; }
        public decimal PurchasePrice { get; set; }
        public int SharesSold { get; set; }
        public int SharesAvailable { get; set; }
        public string ShareSource { get; set; }

    }
}
