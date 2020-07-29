using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.ESPP.Validation
{
    public class ESPPOfferingPeriodValidator : AbstractValidator<ESPPOfferingPeriod>
    {
        public ESPPOfferingPeriodValidator(IESPPValidationRepository repo)
        {
            RuleFor(x => x.Plan.Id != 0);
            RuleFor(x => !string.IsNullOrEmpty(x.OfferingPeriodNumber));
            RuleFor(x => x.BeginDate != null);
            RuleFor(x => x.EndDate != null);
            RuleFor(x => x.OfferingPeriodDuration != null);
            RuleFor(x => x.PurchasePeriodDuration != null);
            RuleFor(x => x.PurchasesAndContributions.DiscountRate != null);
            RuleFor(x => x.PurchasesAndContributions.TerminationContributionTreatment != null);
            RuleFor(x => x)
                .Must(x => HasValidBeginDate(x.BeginDate, x.Plan.Id, repo))
                .When(x => x.Plan.Id != 0 && x.BeginDate.HasValue)
                .WithMessage("Offering period begin date cannot be before plan effective date");
            RuleFor(x => x)
                .Must(x => IsOfferingPeriodNumberUnique(x.Plan.Id, x.OfferingPeriodNumber, repo, x.Id))
                .When(x => x.Plan.Id != 0 && !string.IsNullOrEmpty(x.OfferingPeriodNumber))
                .WithMessage("Offering period number must be unique per plan.");
            RuleFor(x => x)
                .Must(x => x.ESPPSaleRestriction.Days >= 1 && x.ESPPSaleRestriction.Days <= 31
                           && x.ESPPSaleRestriction.Months >= 1 && x.ESPPSaleRestriction.Months <= 12
                           && x.ESPPSaleRestriction.Years >= 1 && x.ESPPSaleRestriction.Years <= 10
                )
                .When(x => x.ESPPSaleRestriction != null && x.ESPPSaleRestriction.Enabled)
                .WithMessage("Error in ESPP Sale Restriction Period");
        }

        private bool HasValidBeginDate(DateTime? beginDate, int planId, IESPPValidationRepository repo)
        {
            return repo.IsValidOfferingPeriodBeginDate(beginDate.Value, planId);
        }

        private bool IsOfferingPeriodNumberUnique(int planId, string offeringPeriodNumber, IESPPValidationRepository repo, int offeringPeriodId)
        {
            return repo.IsOfferingPeriodUniqueUnderPlan(planId, offeringPeriodNumber, offeringPeriodId);
        }
    }
}
