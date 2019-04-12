using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class AwardOptionsDTO
    {
        public Dictionary<int, string> Plans { get; set; }
        public List<VestingTemplateDTO> VestingTemplates { get; set; }
        public Dictionary<int, string> GrantPackageCodes { get; set; }
        public List<PerformanceCycleParameterDTO> PerformanceSchedules { get; set; }
        public List<string> AwardLabels { get; set; }

        public AwardOptionsDTO()
        {
            Plans = new Dictionary<int, string>();
            VestingTemplates = new List<VestingTemplateDTO>();
            GrantPackageCodes = new Dictionary<int, string>();
            PerformanceSchedules = new List<PerformanceCycleParameterDTO>();
            AwardLabels = new List<string>();
        }
    }
}
