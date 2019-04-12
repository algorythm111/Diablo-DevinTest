using System.Collections.Generic;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEligibilityOptions
    {
        public List<Dictionary<int, string>> District { get; set; }
        public List<Dictionary<int, string>> State { get; set; }
        public List<Dictionary<int, string>> Country { get; set; }
        public List<Dictionary<int, string>> UserAuthenticationFields { get; set; }
    }
}
