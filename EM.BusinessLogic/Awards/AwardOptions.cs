using System.Collections.Generic;
using EM.BusinessLogic.Companies;

namespace EM.BusinessLogic.Awards
{
    public class AwardOptions
    {
        public List<AwardPlan> Plans { get; set; }
        public List<VestingTemplate> VestingTemplates { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
        public Dictionary<int, List<string>> GrantFields { get; set; }
        public List<PerformanceCycleParameter> PerformanceSchedules { get; set; }
        public List<string> AwardLabels { get; set; }

        public AwardOptions()
        {
            Plans = new List<AwardPlan>();
            VestingTemplates = new List<VestingTemplate>();
            GrantPackageCodes = new Dictionary<int, string>();
            PerformanceSchedules = new List<PerformanceCycleParameter>();
            AwardLabels = new List<string>();
            GrantFields = new Dictionary<int, List<string>>();
        }
    }
}
