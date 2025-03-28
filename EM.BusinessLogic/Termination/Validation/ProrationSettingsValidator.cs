using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class ProrationSettingsValidator : AbstractValidator<ProrationSettings>
    {
        public ProrationSettingsValidator()
        {
            RuleFor(x => x.Ratio).NotEmpty();
            RuleFor(x => x.TranchesToProrate).NotEmpty();
            RuleFor(x => x.VestingOnProratedShares).NotEmpty();

            RuleFor(x => x.ConstantProrationOf)
                .InclusiveBetween(0, 100)
                .When(x => x.Ratio == "Constant")
                .WithMessage("Constant proration must be between 0 and 100 percent.");

            RuleFor(x => x.MinimumActivePeriod)
                .GreaterThan(0)
                .When(x => x.UseMinimumRequiredServicePeriod)
                .WithMessage("Minimum active period must be greater than 0 if required service period is used.");

            RuleFor(x => x.MinimumActiveTimeUnit)
                .NotEmpty()
                .When(x => x.UseMinimumRequiredServicePeriod)
                .WithMessage("Minimum active period type must be specified if a period is used.");

            RuleFor(x => x.CreditForMonthOfServiceDay)
                .InclusiveBetween(1, 31)
                .When(x => x.CreditForPartialMonths)
                .WithMessage("Credit for month of service day must be between 1 and 31.");

            RuleFor(x => x.MinimumRequiredServicePeriod)
                .GreaterThan(0)
                .When(x => x.UseMinimumRequiredServicePeriod)
                .WithMessage("Minimum required service period must be greater than 0 if the flag is enabled.");

            RuleFor(x => x.MinimumRequiredServicePeriodType)
                .NotEmpty()
                .When(x => x.UseMinimumRequiredServicePeriod)
                .WithMessage("Minimum required service period type must be specified.");

            RuleFor(x => x.NumeratorStartDate).NotEmpty();
            RuleFor(x => x.NumeratorStartDateType).NotEmpty();
            RuleFor(x => x.NumeratorEndDateType).NotEmpty();

            RuleFor(x => x.DenominatorStartDate).NotEmpty();
            RuleFor(x => x.DenominatorStartDateType).NotEmpty();
            RuleFor(x => x.DenominatorEndDateType).NotEmpty();
            RuleFor(x => x.DenominatorEndDate).NotEmpty();

            RuleFor(x => new { x.TermRuleId, x.QualificationId })
                .Must(ids =>
                    (ids.TermRuleId.HasValue && !ids.QualificationId.HasValue) ||
                    (!ids.TermRuleId.HasValue && ids.QualificationId.HasValue)
                )
                .WithMessage("Either TermRuleId or QualificationId must be provided, but not both.");
        }
    }
}