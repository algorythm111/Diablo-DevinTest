using System.Collections.Generic;
namespace EM.DTO.ESPP
{
    public class ESPPEligibilityOptionsDTO
    {
        public List<Dictionary<int, string>> District { get; set; }
        public List<Dictionary<int, string>> State { get; set; }
        public List<Dictionary<int, string>> Country { get; set; }
        public List<Dictionary<int, string>> UserAuthenticationFields { get; set; }
    }
}

