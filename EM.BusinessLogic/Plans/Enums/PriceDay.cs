using System.ComponentModel;

namespace EM.BusinessLogic.Plans.Enums
{
    public enum PriceDay
    {
        [Description("Prior Day")]
        PriorDay,
        [Description("Transaction Day")]
        TransactionDay
    }
}
