using System.Collections.Generic;

namespace EM.DTO.ESPP
{
    public class ESPPVolatilityRateOptionsDTO
    {
        public List<Dictionary<int, string>> SecurityList { get; set; }
        public List<Dictionary<int, string>> PlanList { get; set; }
        public List<Dictionary<int, string>> OpList { get; set; }
        public List<Dictionary<int, string>> PpList { get; set; }
        public ESPPVolatilityRateDTO VolatilityRate { get; set; }
     }
}
