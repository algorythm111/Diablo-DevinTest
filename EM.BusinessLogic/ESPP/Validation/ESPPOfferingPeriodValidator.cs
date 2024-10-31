using System;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;
using Datadog.Trace.Annotations;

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
                .Must(x => x.ESPPSaleRestriction.Days >= 0 && x.ESPPSaleRestriction.Days <= 31
                           && x.ESPPSaleRestriction.Months >= 0 && x.ESPPSaleRestriction.Months <= 12
                           && x.ESPPSaleRestriction.Years >= 0 && x.ESPPSaleRestriction.Years <= 10
                )
                .When(x => x.ESPPSaleRestriction != null && x.ESPPSaleRestriction.Enabled)
                .WithMessage("Error in ESPP Sale Restriction Period");
            RuleFor(x => x.ElectionSettings).SetValidator(new ESPPElectionSettingsValidator());
        }

        [Trace]
        private bool HasValidBeginDate(DateTime? beginDate, int planId, IESPPValidationRepository repo)
        {
            return repo.IsValidOfferingPeriodBeginDate(beginDate.Value, planId);
        }

        [Trace]
        private bool IsOfferingPeriodNumberUnique(int planId, string offeringPeriodNumber, IESPPValidationRepository repo, int offeringPeriodId)
        {
            return repo.IsOfferingPeriodUniqueUnderPlan(planId, offeringPeriodNumber, offeringPeriodId);
        }
    }
}
