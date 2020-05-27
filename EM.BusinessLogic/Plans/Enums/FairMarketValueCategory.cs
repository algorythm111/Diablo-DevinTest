using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum FairMarketValueCategory
    {
        [Description("Options")]
        Options,
        [Description("Special")]
        Special,
        [Description("ESPP")]
        ESPP,
        [Description("Proxy")]
        Proxy,
        [Description("Restricted Stock")]
        RestrictedStock,
        [Description("Profit Interest")]
        ProfitInterest
    }
}
