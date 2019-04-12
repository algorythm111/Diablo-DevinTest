using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;


namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPPlanValidator : AbstractValidator<ESPPPlan>
    {
        public ESPPPlanValidator(IESPPValidationRepository validationRepository, int companyId)
        {
            RuleFor(x => x).Must(x => IsPlanNumberUnique(x.PlanNumber, x.Security.Id, x.Id, validationRepository)).WithMessage("Plan number must be unique.");
            RuleFor(x => x.PlanName != null);
            RuleFor(x => x.Security != null);
            RuleFor(x => x.EffectiveDate != null);
            RuleFor(x => x.ExpirationDate != null);
            RuleFor(x => x.OfferingPeriodDurationMonths > 0 );
            RuleFor(x => x.PurchaseDurationMonths > 0);
            RuleFor(x => x.DiscountRate>0);
            RuleFor(x => x.TerminationContribType != null);
            RuleFor(x => x.BlackScholesCalcType != null);
        }

        public bool IsPlanNumberUnique(int planNumber, int securityId, int planId, IESPPValidationRepository repo)
        {
            return repo.IsPlanNumberUnique(planNumber, securityId, planId);
        }
    }
}
