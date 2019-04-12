using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Awards
{
    public class DividendEquivalentConfiguration
    {
        public AwardType AwardType { get; set; }
        public DividendEquivalentType DividendEquivalentType { get; set; }
        public DividendEquivalentVestingMethod DividendEquivalentVestingMethod { get; set; }
    }
}
