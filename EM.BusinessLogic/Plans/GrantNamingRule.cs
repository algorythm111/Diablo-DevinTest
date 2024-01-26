using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Plans
{
    public class GrantNamingRule
    {
        public AwardType AwardType { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
    }
}
