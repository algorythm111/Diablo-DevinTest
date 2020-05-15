using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Awards
{
    public class PerformanceProfitInterestDTO : PerformanceRestrictedAwardDTO
    {
        public decimal GrantPrice { get; set; }
        public string PiuVestingType { get; set; }
        public string PiuDistributionMethod { get; set;  }
        public bool PIUREQ100PCTVESTING { get; set; }
    }
}
