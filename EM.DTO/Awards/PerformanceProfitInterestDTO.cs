using System;

namespace EM.DTO.Awards
{
    public class PerformanceProfitInterestDTO : PerformanceRestrictedAwardDTO
    {
        public decimal GrantPrice { get; set; }
        public string PiuVestingType { get; set; }
        public string PiuDistributionMethod { get; set;  }
        public bool PIUREQ100PCTVESTING { get; set; }
        public DateTime? PiuPerformanceTrueUpProcessedDate { get; set; }
        public decimal? PiuSharesRepurchased { get; set; }
    }
}
