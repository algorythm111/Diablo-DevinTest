using System.ComponentModel;

namespace EM.BusinessLogic.Transactions.Enums
{
    public enum DispositionSource
    {
        [Description("At Exercise (SDS)")]
        AtExerciseSDS,
        [Description("At Exercise (WHTC)")]
        AtExerciseWHTC,
        [Description("At Exercise (SDS/WHTC)")]
        AtExerciseSDSWHTC,
        Sale,
        Gift,
        Other
    }
}
