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
            RuleFor(x => x.VestingType).NotEmpty();
            RuleFor(x => x.VestingType).Equals(PiuVestingType.TimeBased);
            RuleFor(x => x.DistributionMethod).NotNull();
        }
    }
}
