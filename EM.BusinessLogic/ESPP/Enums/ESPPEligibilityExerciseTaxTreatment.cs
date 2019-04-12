using System.ComponentModel;


namespace EM.BusinessLogic.ESPP.Enums
{
    public enum ESPPEligibilityExerciseTaxTreatment
    {
        [Description("Payment(with Exercise)")]
        Payment,
        [Description("Payroll (deduction)")]
        Payroll,
        [Description("Form 1099 Reporting")]
        Form1099
    }
}
