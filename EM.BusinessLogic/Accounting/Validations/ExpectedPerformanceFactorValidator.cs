using Datadog.Trace.Annotations;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ExpectedPerformanceFactorValidator : AbstractValidator<ExpectedPerformanceFactor>
    {
        private decimal? _minPerfFactor;
        private decimal? _maxPerfFactor;

        public ExpectedPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.PerformanceFactor)
            .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x => ValidateExpectedPerformanceFactor(repo, x))
                .WithMessage(x =>
                    $"Expense Performance Factor must be between min and max metric definitions ({_minPerfFactor} to {_maxPerfFactor})");
        }
        [Trace]
        private bool IsPerformanceHybridModelEnabled(IAccountingValidationRepository repo, ExpectedPerformanceFactor performanceFactor)
        {
            return repo.IsPerformanceHybridModelEnabled(performanceFactor.CompanyId);
        }

        [Trace]
        private bool ValidateExpectedPerformanceFactor(IAccountingValidationRepository repo, ExpectedPerformanceFactor performanceFactor)
        {
            (_minPerfFactor, _maxPerfFactor) = repo.GetMinMaxPerformanceFactors(performanceFactor);

            if (!_minPerfFactor.HasValue || !_maxPerfFactor.HasValue)
                return true;

            return performanceFactor.PerformanceFactor >= _minPerfFactor.Value &&
                   performanceFactor.PerformanceFactor <= _maxPerfFactor.Value;
        }
    }
}
