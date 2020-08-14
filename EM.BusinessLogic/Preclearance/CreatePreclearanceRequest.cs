using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class CreatePreclearanceRequest
    {
        public decimal? GrantId { get; set; }
        public decimal? LotId { get; set; }
        public decimal SharesRequested { get; set; }
    }
}
