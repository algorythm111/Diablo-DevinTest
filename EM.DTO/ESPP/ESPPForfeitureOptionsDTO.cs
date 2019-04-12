using System.Collections.Generic;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPForfeitureOptionsDTO
    {
        public List<Dictionary<int, string>> ExperienceGroups { get; set; }
        public List<Dictionary<int, string>> PpMonths { get; set; }
    }
}
