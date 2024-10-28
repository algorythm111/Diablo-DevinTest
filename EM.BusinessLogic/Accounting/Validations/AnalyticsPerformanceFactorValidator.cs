using EM.BusinessLogic.Accounting.PerformanceFactors;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class AnalyticsPerformanceFactorValidator : AbstractValidator<AnalyticsPerformanceFactor>
    {
        public AnalyticsPerformanceFactorValidator(IAccountingValidationRepository repo)
        {
            RuleFor(x => x.GrantDate).NotEmpty();
            RuleFor(x => x.AnalyticsPerfFactor).GreaterThanOrEqualTo(0);

            RuleFor(x => x).Must(x => IsUniqueAnalyticsPerformanceFactor(repo, x.CompanyId, x.AwardType.ToString(), x.GrantDate, x.AwardNumber, x.AnalyticsPerfFactor, x.Plan)).WithMessage("Duplicate Analytics Performance Factor found.");
        }

        [Trace]
        private bool IsUniqueAnalyticsPerformanceFactor(IAccountingValidationRepository repo, int companyId, string awardType, DateTime grantDate, string awardNumber, decimal apf, int planId)
        {
            return repo.IsUniqueAnalyticsPerformanceFactor(companyId, awardType, grantDate, awardNumber, apf, planId);
        }
    }
}
