using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class AwardFairValueOverrideValidator : AbstractValidator<AwardFairValueOverride>
    {
        public AwardFairValueOverrideValidator()
        {
            RuleFor(x => x.FairValue).GreaterThanOrEqualTo(0).WithMessage("Fair Value cannot be negative");
        }
    }
}
