using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExpectedPerformanceFactorValidator : AbstractValidator<ExpectedPerformanceFactor>
    {
        public ExpectedPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.PerformanceFactor)
            .GreaterThanOrEqualTo(0)
            .Must((performanceFactor, expectedVestFactor) =>
                IsPerformanceHybridModelEnabled(repo, performanceFactor) &&
                (performanceFactor.MinimumPerformanceFactor.HasValue && performanceFactor.MaximumPerformanceFactor.HasValue ?
                (expectedVestFactor >= performanceFactor.MinimumPerformanceFactor &&
                expectedVestFactor <= performanceFactor.MaximumPerformanceFactor) : true))
            .WithMessage(x => $"EPS Performance Factor must be between min and max metric definitions ({x.MinimumPerformanceFactor} and {x.MaximumPerformanceFactor})");
        }
        [Trace]
        private bool IsPerformanceHybridModelEnabled(IAccountingValidationRepository repo, ExpectedPerformanceFactor performanceFactor)
        {
            return repo.IsPerformanceHybridModelEnabled(performanceFactor.CompanyId);
        }
    }
}
