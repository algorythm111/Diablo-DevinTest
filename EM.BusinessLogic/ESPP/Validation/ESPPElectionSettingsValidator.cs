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
            RuleFor(e => e.PayrollDeductionsPortalInstuctions).MaximumLength(1000).WithMessage("Couldn't save offering period: Maximum character count in payroll deduction field has been exceeded.");
            RuleFor(e => e.LockoutPortalInstructions).MaximumLength(1000).WithMessage("Couldn't save offering period: Maximum character count in lockout field has been exceeded.");
            RuleFor(e => e.WithdrawalPortalInstructions).MaximumLength(1000).WithMessage("Couldn't save offering period: Maximum character count in withdrawal field has been exceeded.");
            RuleFor(e => e.SuspensionPortalInstruction).MaximumLength(1000).WithMessage("Couldn't save offering period: Maximum character count in suspension field has been exceeded.");
        }
    }
}
