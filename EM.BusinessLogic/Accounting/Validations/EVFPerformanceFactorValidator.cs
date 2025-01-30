using System;
using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System.Collections.Generic;
using EM.DTO.Companies;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class EVFPerformanceFactorValidator : AbstractValidator<EVFPerformanceFactor>
    {
        public EVFPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.ExpectedVestFactor).GreaterThanOrEqualTo(0);
            RuleFor(x => x.AsOfDate).NotEmpty();

            RuleFor(x => x).Must(x => IsUniqueEVF(repo, x)).WithMessage("Duplicate EVF found.");
        }

        [Trace]
        private bool IsUniqueEVF(IAccountingValidationRepository repo,  EVFPerformanceFactor performanceFactor)
        {
            return repo.IsUniqueEVF(performanceFactor);
        }
    }
}
