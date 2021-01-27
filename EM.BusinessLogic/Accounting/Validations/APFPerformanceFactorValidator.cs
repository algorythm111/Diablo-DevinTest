using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class APFPerformanceFactorValidator : AbstractValidator<APFPerformanceFactor>
    {
        public APFPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.AnalyticsPerformanceFactor).GreaterThanOrEqualTo(0);

            RuleFor(x => x).Must(x => IsUniqueAPF(repo, x.CompanyId, x.AwardType.ToString(), x.GrantDate, x.AwardNumber, x.AnalyticsPerformanceFactor, x.Plan)).WithMessage("Duplicate APF found.");
        }

        [Trace]
        private bool IsUniqueAPF(IAccountingValidationRepository repo, int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId)
        {
            return repo.IsUniqueAPF(companyId, awardType, grantDate, awardNumber, apf, planId);
        }
    }
}
