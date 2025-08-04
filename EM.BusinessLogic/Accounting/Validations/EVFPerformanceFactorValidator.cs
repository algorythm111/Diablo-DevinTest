using System;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class EVFPerformanceFactorValidator : AbstractValidator<EVFPerformanceFactor>
    {
        private decimal? _minPerfFactor;
        private decimal? _maxPerfFactor;

        public EVFPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.ExpectedVestFactor)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x)
                .Must(x => ValidateExpectedVestFactor(repo, x))
                .WithMessage(x =>
                    $"Expense Performance Factor must be between min and max metric definitions ({_minPerfFactor} to {_maxPerfFactor})");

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

        [Trace]
        private bool ValidateExpectedVestFactor(IAccountingValidationRepository repo, EVFPerformanceFactor performanceFactor)
        {
            (_minPerfFactor, _maxPerfFactor) = repo.GetMinMaxPerformanceFactors(performanceFactor);
            
            if (!_minPerfFactor.HasValue || !_maxPerfFactor.HasValue)
                return true;

            return performanceFactor.ExpectedVestFactor >= _minPerfFactor.Value &&
                   performanceFactor.ExpectedVestFactor <= _maxPerfFactor.Value;
        }
    }
}
