using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.LongShares
{
    public class CancelFixResult
    {
        public decimal? FixOrderId { get; set; }
        public string Messages { get; set; }
        public bool Successful { get; set; }
    }
}
