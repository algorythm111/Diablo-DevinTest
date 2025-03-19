using System.ComponentModel;

namespace EM.BusinessLogic.Awards.Enums
{
    public enum ExpenseTreatment
    {
        Accelerate,
        Reverse,
        [Description("Continue to Expense")]
        ContinuetoExpense
    }
}