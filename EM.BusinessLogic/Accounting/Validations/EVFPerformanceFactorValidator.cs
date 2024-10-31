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
            RuleFor(x => x.ExpectedVestFactor).GreaterThanOrEqualTo(0);
            RuleFor(x => x.AsOfDate).NotEmpty();

            RuleFor(x => x).Must(x => IsUniqueEVF(repo, x.CompanyId, x.AwardType.ToString(), x.GrantDate, x.AsOfDate, x.AwardNumber, x.ExpectedVestFactor, x.Plan, x.GrantPackageCodeId)).WithMessage("Duplicate EVF found.");
        }

        [Trace]
        private bool IsUniqueEVF(IAccountingValidationRepository repo,  int companyId, string awardType, DateTime grantDate, DateTime asOfDate, string awardNumber, decimal evf,  int planId, int grantPackageCodeId)
        {
            return repo.IsUniqueEVF(companyId, awardType, grantDate, asOfDate, awardNumber, evf, planId, grantPackageCodeId);
        }
    }
}
