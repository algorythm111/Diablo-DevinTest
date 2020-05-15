using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Awards.Validation
{
    public class PerformanceProfitInterestValidator<T> : PerformanceRestrictedAwardValidator<T> where T : PerformanceProfitInterest
    {
        public PerformanceProfitInterestValidator(IAwardValidationRepository repo) : base(repo)
        {
            RuleFor(x => x.GrantPrice).GreaterThanOrEqualTo(0);
            RuleFor(x => x.PiuVestingType).NotEmpty();
            RuleFor(x => x.PiuVestingType).Equals(PiuVestingType.PerformanceBased);
            RuleFor(x => x.PiuDistributionMethod).NotEqual(PiuDistributionMethod.Unspecified);
        }
    }
}
