using EM.BusinessLogic.Awards.Overrides;
using EM.BusinessLogic.Plans.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PlanProvisionOverrideValidator : AbstractValidator<PlanProvisionOverride>
    {
        public PlanProvisionOverrideValidator()
        {
            RuleForEach(x => x.TerminationOverrides).SetValidator(new TerminationConfigurationValidator());
        }
    }
}
