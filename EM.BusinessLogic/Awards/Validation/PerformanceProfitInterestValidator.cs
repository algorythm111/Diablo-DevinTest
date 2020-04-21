using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceProfitInterestValidator<T> : PerformanceRestrictedAwardValidator<T> where T : PerformanceProfitInterest
    {
        public PerformanceProfitInterestValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.GrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.VestingType).NotEmpty();
            RuleFor(x => x.VestingType).Equals(ProfitInterestVestingType.PerformanceBased);
            RuleFor(x => x.DistributionMethod).NotNull();
        }
    }
}
