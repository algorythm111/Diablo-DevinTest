using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class OptionFairValueOverrideValidator : AbstractValidator<OptionFairValueOverride>
    {
        public OptionFairValueOverrideValidator()
        {
            RuleFor(x => x.FairValue).GreaterThanOrEqualTo(0).WithMessage("Fair Value cannot be negative");
        }
    }
}
