using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ProfitInterestValidator<T> : RestrictedAwardValidator<T> where T : ProfitInterest
    {
        public ProfitInterestValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.GrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PiuVestingType).NotNull();
            RuleFor(x => x.PiuVestingType).Equals(PiuVestingType.TimeBased);
            RuleFor(x => x.PiuDistributionMethod).NotEqual(PiuDistributionMethod.Unspecified);
            RuleFor(x => x.ExitVestTriggerMultiple).GreaterThan(0).LessThan(1000)
                .When(o => o.ExitVestTriggerMultiple.HasValue && o.ExitVestTriggerMultiple > 0);
        }
    }
}
