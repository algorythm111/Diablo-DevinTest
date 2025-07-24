using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;
using EM.BusinessLogic.Features.Enums;


namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPPlanValidator : AbstractValidator<ESPPPlan>
    {
        public ESPPPlanValidator(IESPPValidationRepository validationRepository, int companyId)
        {
            RuleFor(x => x).Must(x => IsPlanNumberUnique(x.PlanNumber, x.Security.Id, x.Id, validationRepository)).WithMessage("Plan number must be unique.");
            RuleFor(x => x.PlanName != null);
            RuleFor(x => x.ClientPlanName).MaximumLength(150);
            RuleFor(x => x.Security != null);
            RuleFor(x => x.EffectiveDate != null);
            RuleFor(x => x.ExpirationDate != null);
            RuleFor(x => x.OfferingPeriodDurationMonths > 0);
            RuleFor(x => x.PurchaseDurationMonths > 0);
            RuleFor(x => x.DiscountRate > 0);
            RuleFor(x => x.TerminationContribType != null);
            RuleFor(x => x.BlackScholesCalcType != null);
            RuleFor(x => x.PlanCurrency)
                .Must((x) => validationRepository.IsValidPlanCurrency(x, companyId))
                .When((x) => validationRepository.IsMultiCurrencyEnabled(companyId))
                .WithMessage("Plan Currency must be in Company currencies");
            RuleFor(x => x.UseShareWithholding)
                .Must((plan, useShareWithholding) => !useShareWithholding || IsTaxGroupEnabledAndNonQualified423Plan(plan, companyId, validationRepository))
                .WithMessage("Share Withholding can be enabled only when plan is nonqualified and Tax Group Feature is enabled.");

        }

        [Trace]
        public bool IsPlanNumberUnique(int planNumber, int securityId, int planId, IESPPValidationRepository repo)
        {
            return repo.IsPlanNumberUnique(planNumber, securityId, planId);
        }

        [Trace]
        public bool IsTaxGroupEnabledAndNonQualified423Plan(ESPPPlan plan, int companyId, IESPPValidationRepository repo)
        {
            return repo.IsFeatureEnabled(FeatureCode.EnableTaxGroup, companyId).Enabled && plan.Qualified423Plan == 'N';
        }
    }
}
