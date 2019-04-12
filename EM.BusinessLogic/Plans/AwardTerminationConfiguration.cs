using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;

namespace EM.BusinessLogic.Plans
{
    public class AwardTerminationConfiguration
    {
        public AwardType AwardType { get; set; }
        public List<TerminationConfiguration> TerminationConfigurations { get; set; }

        public AwardTerminationConfiguration()
        {
            TerminationConfigurations = new List<TerminationConfiguration>();
        }
    }
}
