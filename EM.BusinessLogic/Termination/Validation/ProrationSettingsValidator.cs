using Datadog.Trace.Annotations;
using EM.BusinessLogic.Common.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class ProrationSettingsValidator : AbstractValidator<ProrationSettings>
    {
        public ProrationSettingsValidator()
        {
            RuleFor(x => x.TranchesToProrate).NotEmpty();
            RuleFor(x => x.VestingOnProratedShares).NotEmpty();

            RuleFor(x => x.ConstantProrationOf)
                .InclusiveBetween(0, 100);

            RuleFor(x => x.TerminationDatePlusMonths)
                .GreaterThanOrEqualTo(0)
                .Null().When(x => x.VestingOnProratedShares != "A", ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.CreditForMonthOfServiceDay)
                .InclusiveBetween(1, 31)
                .Null().When(x => GetFractionType(x.NumeratorRounding) != CommonDateType.Months, ApplyConditionTo.CurrentValidator);

            RuleFor(x => x)
                .Must(x => GetFractionType(x.NumeratorRounding) == GetFractionType(x.DenominatorRounding))
                .WithMessage("Numerator and denominator must have the same type.");

            RuleFor(x => x.DenominatorEndDate).NotEqual("I").When(x => x.TranchesToProrate == "A");
            RuleFor(x => x.MonthsConstant).NotNull().GreaterThanOrEqualTo(0).When(x => x.DenominatorRounding == "H");

            When(x => x.ConstantProrationOf == null, () =>
            {
                RuleFor(x => x.NumeratorRounding).NotEmpty();
                RuleFor(x => x.DenominatorRounding).NotEmpty();
                RuleFor(x => x.NumeratorStartDate).NotEmpty();
                RuleFor(x => x.NumeratorStartDateType).NotEmpty();
                RuleFor(x => x.NumeratorEndDateType).NotEmpty();

                When(x => x.DenominatorRounding != "H", () =>
                {
                    RuleFor(x => x.DenominatorStartDate).NotEmpty();
                    RuleFor(x => x.DenominatorStartDateType).NotEmpty();
                    RuleFor(x => x.DenominatorEndDate).NotEmpty();
                    RuleFor(x => x.DenominatorEndDateType).NotEmpty();
                }).Otherwise(() =>
                {
                    RuleFor(x => x.DenominatorStartDate).Null();
                    RuleFor(x => x.DenominatorStartDateType).Null();
                    RuleFor(x => x.DenominatorEndDate).Null();
                    RuleFor(x => x.DenominatorEndDateType).Null();
                });
            });
        }

        [Trace]
        private CommonDateType? GetFractionType(string code)
        {
            switch (code)
            {
                case "A":
                case "B":
                case "C":
                    return CommonDateType.Days;
                case "D":
                case "E":
                case "F":
                case "H":
                    return CommonDateType.Months;
                case "G":
                    return CommonDateType.Years;
                default:
                    return null;
            }
        }
    }
}