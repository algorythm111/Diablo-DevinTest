using EM.BusinessLogic.ESPP.Enums;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPPlanFMVDefinition
    {
        public int PlanId { get; set; }
        public ESPPPlanFMVDef FMVType { get; set; }
        public ESPPPlanFMVBasis FMVBasis { get; set; }
        public ESPPPlanFMVDayRule FMVDayRule { get; set; }
        public ESPPPlanFMVClosedMarketRule FMVClosedMarketRule { get; set; }
    }
}
