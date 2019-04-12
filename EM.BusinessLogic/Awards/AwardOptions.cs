using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public class AwardOptions
    {
        public Dictionary<int,string> Plans { get; set; }
        public List<VestingTemplate> VestingTemplates { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
        public List<PerformanceCycleParameter> PerformanceSchedules { get; set; }
        public List<string> AwardLabels { get; set; }

        public AwardOptions()
        {
            Plans = new Dictionary<int, string>();
            VestingTemplates = new List<VestingTemplate>();
            GrantPackageCodes = new Dictionary<int, string>();
            PerformanceSchedules = new List<PerformanceCycleParameter>();
            AwardLabels = new List<string>();
        }
    }
}
