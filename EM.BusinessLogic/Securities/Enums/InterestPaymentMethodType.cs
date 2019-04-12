using System.ComponentModel;

namespace EM.BusinessLogic.Securities.Enums
{
    public enum InterestPaymentMethodType
    {
        [Description("Accrued")]
        Accrued = 1,
        [Description("Paid in Cash")]
        PaidInCash = 2,
        [Description(null)]
        Unknown = 0
    }
}