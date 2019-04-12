using System.ComponentModel;

namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPPlanPostPurchaseResidualHandling
    {
        [Description("Refund")]
        Refund,
        [Description("Carry-Forward to next Purchase")]
        CarryForward
    }
}
