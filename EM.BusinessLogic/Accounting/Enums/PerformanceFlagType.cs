using System.ComponentModel;

namespace EM.BusinessLogic.Accounting.Enums
{
    public enum PerformanceFlagType
    {
        Probable,
        [Description("Reasonably Probable")]
        ReasonablyProbable,
        Improbable
    }
}
