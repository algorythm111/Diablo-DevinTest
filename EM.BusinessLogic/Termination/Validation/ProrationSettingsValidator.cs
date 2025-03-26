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

            RuleFor(x => x.MinimumRequiredServicePeriod)
                .GreaterThan(0)
                .When(x => !string.IsNullOrEmpty(x.MinimumRequiredServicePeriodType))
                .WithMessage("Minimum required service period must be greater than 0 if a type is selected.");

            RuleFor(x => x.MinimumRequiredServicePeriodType)
                .NotEmpty()
                .When(x => x.MinimumRequiredServicePeriod.HasValue)
                .WithMessage("Minimum required service period type must be specified if a period is set.");

            RuleFor(x => x.CreditForMonthOfServiceDay)
                .InclusiveBetween(1, 31)
                .When(x => x.CreditForPartialMonths)
                .WithMessage("Credit for month of service day must be between 1 and 31.");

            RuleFor(x => x.TerminationDatePlusMonths)
                .GreaterThanOrEqualTo(0)
                .When(x => x.VestingOnProratedShares == "A" || x.VestingOnProratedShares == "B")
                .WithMessage("Termination Date Plus Months must be non-negative for accelerated vesting options.");

            RuleFor(x => x.Numerator).SetValidator(new ProrationNumeratorValidator());
            RuleFor(x => x.Denominator).SetValidator(new ProrationDenominatorValidator());
        }
    }

    public class ProrationNumeratorValidator : AbstractValidator<ProrationNumerator>
    {
        public ProrationNumeratorValidator()
        {
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.StartDateType).NotEmpty();
            RuleFor(x => x.EndDateType).NotEmpty();
        }
    }

    public class ProrationDenominatorValidator : AbstractValidator<ProrationDenominator>
    {
        public ProrationDenominatorValidator()
        {
            Include(new ProrationNumeratorValidator());
            RuleFor(x => x.EndDate).NotEmpty();
        }
    }
}