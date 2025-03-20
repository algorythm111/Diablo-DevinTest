using System.ComponentModel;

namespace EM.DTO.Plans.Enums
{
    /// <summary>
    /// Represent Cancellation Expense Treatment at Plan level.
    /// </summary>
    public enum CancellationExpenseTreatment
    {
        Accelerate,
        Reverse,
        [Description("Continue to Expense")]
        ContinuetoExpense
    }
}
