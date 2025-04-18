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

    /// <summary>
    /// Represent Share Distribution at Plan level.
    /// </summary>
    public enum SharesDistribution : byte
    {
        LIFO = 1,
        FIFO = 2,
        Prorated = 3
    }
}
