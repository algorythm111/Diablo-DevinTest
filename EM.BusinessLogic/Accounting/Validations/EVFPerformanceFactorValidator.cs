using System;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class EVFPerformanceFactorValidator : AbstractValidator<EVFPerformanceFactor>
    {
        public EVFPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.ExpectedVestFactor)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x =>
                    x.MinimumPerformanceFactor.HasValue &&
                    x.MaximumPerformanceFactor.HasValue
                        ? x.ExpectedVestFactor >= x.MinimumPerformanceFactor &&
                          x.ExpectedVestFactor <= x.MaximumPerformanceFactor
                        : true)
                .When(x => IsPerformanceHybridModelEnabled(repo, x))
                .WithMessage(x =>
                    $"Expense Performance Factor must be between min and max metric definitions ({x.MinimumPerformanceFactor} to {x.MaximumPerformanceFactor})");

            RuleFor(x => x.AsOfDate).NotEmpty();

            RuleFor(x => x).Must(x => IsUniqueEVF(repo, x)).WithMessage("Duplicate EVF found.");
        }

        [Trace]
        private bool IsUniqueEVF(IAccountingValidationRepository repo,  EVFPerformanceFactor performanceFactor)
        {
            return repo.IsUniqueEVF(performanceFactor);
        }

        [Trace]
        private bool IsPerformanceHybridModelEnabled(IAccountingValidationRepository repo, EVFPerformanceFactor performanceFactor)
        {
            return repo.IsPerformanceHybridModelEnabled(performanceFactor.CompanyId);
        }
    }
}
