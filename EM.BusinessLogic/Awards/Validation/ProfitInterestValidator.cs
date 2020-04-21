using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class ProfitInterestValidator<T> : RestrictedAwardValidator<T> where T : ProfitInterest
    {
        public ProfitInterestValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.GrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.VestingType).NotEmpty();
            RuleFor(x => x.VestingType).Equals(ProfitInterestVestingType.TimeBased);
            RuleFor(x => x.DistributionMethod).NotNull();
        }
    }
}
