
namespace EM.DTO.Awards
{
    public class ProfitInterestDTO : RestrictedAwardDTO
    {
        public decimal GrantPrice { get; set; }
        public string VestingType { get; set;  }
        public string DistributionMethod { get; set;  }
    }
}
