
namespace EM.DTO.Awards
{
    public class ProfitInterestDTO : RestrictedAwardDTO
    {
        public decimal GrantPrice { get; set; }
        public string PiuVestingType { get; set;  }
        public string PiuDistributionMethod { get; set;  }
        public bool PIUREQ100PCTVESTING { get; set; } 
        public decimal? ExitVestTriggerMultiple { get; set; }
        public decimal? PiuSharesRepurchased { get; set; }
    }
}
