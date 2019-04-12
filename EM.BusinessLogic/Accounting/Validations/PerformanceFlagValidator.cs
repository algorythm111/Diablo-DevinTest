
using EM.BusinessLogic.Accounting.PerformanceFactors;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class PerformanceFlagValidator : AbstractValidator<PerformanceFlag>
    {
        public PerformanceFlagValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.Flag).NotNull();
        }
    }
}
