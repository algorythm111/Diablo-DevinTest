using EM.DTO.Lookup;

namespace EM.DTO.Termination
{
    public class TerminationRuleActionDTO
    {
        public string TerminationAction { get; set; }

        public int? GracePeriod { get; set; }

        public string GracePeriodUnit { get; set; }

        public int? OptionExpiration { get; set; }

        public string OptionExpirationUnit { get; set; }

        public ProrationSettingsDTO ProrationSettings { get; set; }
        
        public LookupValueDTO FlipTerminationReason { get; set; }
    }
}
