using EM.BusinessLogic.Awards.Overrides;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ForfeitureRateOverrideValidator : AbstractValidator<ForfeitureRateOverride>
    {
        public ForfeitureRateOverrideValidator()
        {
            RuleFor(x => x.ForfeiturePercentage).GreaterThanOrEqualTo(0).WithMessage("Forfeiture Percentage cannot be negative");
        }
    }
}
