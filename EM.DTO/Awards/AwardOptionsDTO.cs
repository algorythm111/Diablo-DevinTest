using System.Collections.Generic;
using EM.DTO.Companies;

namespace EM.DTO.Awards
{
    public class AwardOptionsDTO
    {
        public List<AwardPlanDTO> Plans { get; set; }
        public List<VestingTemplateDTO> VestingTemplates { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
        public Dictionary<int, List<string>> GrantFields { get; set; }
        public List<PerformanceCycleParameterDTO> PerformanceSchedules { get; set; }
        public List<string> AwardLabels { get; set; }

        public AwardOptionsDTO()
        {
            Plans = new List<AwardPlanDTO>();
            VestingTemplates = new List<VestingTemplateDTO>();
            GrantPackageCodes = new Dictionary<int, string>();
            PerformanceSchedules = new List<PerformanceCycleParameterDTO>();
            AwardLabels = new List<string>();
            GrantFields = new Dictionary<int, List<string>>();
        }
    }
}
