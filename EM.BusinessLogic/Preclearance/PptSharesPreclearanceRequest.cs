using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Preclearance
{
    public class PptSharesPreclearanceRequest : PptPreclearanceRequest
    {
        
        public int? LotId { get; set; }
        public string Source { get; set; }
        public decimal? CertificateNumber { get; set; }
        public decimal? LotShares { get; set; }
        public decimal? CostBasis { get; set; }
        public DateTime? DateAcquired { get; set; }
        public string LotStatus { get; set; }
        public decimal? AvailableShares { get; set; }
    }
}
