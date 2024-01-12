using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPElectionSettingsValidator : AbstractValidator<ElectionSettings>
    {
        public ESPPElectionSettingsValidator() 
        {
            RuleFor(e => e.PayrollDeductionsPortalInstuctions).MaximumLength(1000).WithName("Payroll Deductions Portal Instructions");
            RuleFor(e => e.LockoutPortalInstructions).MaximumLength(1000).WithName("Mid Cycle Election Portal Instructions");
            RuleFor(e => e.WithdrawalPortalInstructions).MaximumLength(1000);
            RuleFor(e => e.SuspensionPortalInstruction).MaximumLength(1000);
        }
    }
}
