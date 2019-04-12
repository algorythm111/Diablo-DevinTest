using System.Collections.Generic;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPVolatilityRateOptions
    {
        public List<Dictionary<int, string>> SecurityList { get; set; }
        public List<Dictionary<int, string>> PlanList { get; set; }
        public List<Dictionary<int, string>> OpList { get; set; }
        public List<Dictionary<int, string>> PpList { get; set; }
        public ESPPVolatilityRate VolatilityRate { get; set; }
    }
}