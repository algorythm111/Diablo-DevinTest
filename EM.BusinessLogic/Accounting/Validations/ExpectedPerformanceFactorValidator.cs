using EM.BusinessLogic.Accounting.PerformanceFactors;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExpectedPerformanceFactorValidator : AbstractValidator<ExpectedPerformanceFactor>
    {
        public ExpectedPerformanceFactorValidator()
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.PerformanceFactor).GreaterThanOrEqualTo(0);
        }
    }
}
