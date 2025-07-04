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
            .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x =>
                    x.MinimumPerformanceFactor.HasValue &&
                    x.MaximumPerformanceFactor.HasValue
                        ? x.PerformanceFactor >= x.MinimumPerformanceFactor &&
                          x.PerformanceFactor <= x.MaximumPerformanceFactor
                        : true)
                .When(x => IsPerformanceHybridModelEnabled(repo, x))
                .WithMessage(x =>
                    $"Expense Performance Factor must be between min and max metric definitions ({x.MinimumPerformanceFactor} to {x.MaximumPerformanceFactor})");
        }
        [Trace]
        private bool IsPerformanceHybridModelEnabled(IAccountingValidationRepository repo, ExpectedPerformanceFactor performanceFactor)
        {
            return repo.IsPerformanceHybridModelEnabled(performanceFactor.CompanyId);
        }
    }
}
