using System;
using EM.DTO.Securities;

namespace EM.DTO.ESPP
{
    public class ESPPPlanFMVDefinitionDTO
    {
        public int PlanId { get; set; }
        public string FMVType { get; set; } //enum
        public string FMVBasis { get; set; } //enum
        public string FMVDayRule { get; set; } //enum
        public string FMVClosedMarketRule { get; set; } //enum
    }
}
