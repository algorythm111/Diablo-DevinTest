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
        public string VestingType { get; set; }
        public string DistributionMethod { get; set;  }
    }
}
