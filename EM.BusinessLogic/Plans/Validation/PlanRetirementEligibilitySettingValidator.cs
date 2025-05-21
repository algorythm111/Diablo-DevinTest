using Datadog.Trace.Annotations;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Plans.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    /// <summary>
    /// Validation for Plan retirement eligibility setting business object
    /// </summary>
    public class PlanRetirementEligibilitySettingValidator : AbstractValidator<PlanRetirementEligibilitySetting>
    {
        private const string InvalidEligibilitySetting = "Invalid Eligibility Setting";

        public PlanRetirementEligibilitySettingValidator()
        {
            RuleFor(x => x.TranchesProRate).IsInEnum().WithMessage(InvalidEligibilitySetting);

            RuleFor(x => x)
                .Must(x => GetFractionType(x.NumeratorRounding) == GetFractionType(x.DenominatorRounding))
                .WithMessage("Numerator and denominator must have the same type.");

            RuleFor(x => x.DenominatorEndDate).NotEqual("I").When(x => x.TranchesProRate.Equals(TranchesProRate.All));

            When(x => x.ConstantRatioOf == null && !(x.TranchesProRate.Equals(TranchesProRate.OnlyOutstanding) || x.TranchesProRate.Equals(TranchesProRate.OnlyNextVestingDate)), () =>
            {
                RuleFor(x => x.NumeratorRounding).NotEmpty();
                RuleFor(x => x.DenominatorRounding).NotEmpty();
                RuleFor(x => x.NumeratorStartDate).NotEmpty();
                RuleFor(x => x.NumeratorStartDateType).NotEmpty();

                When(x => x.DenominatorRounding != "H", () =>
                {
                    RuleFor(x => x.DenominatorEndDate).NotEmpty();
                    RuleFor(x => x.DenominatorEndDateType).NotEmpty();
                }).Otherwise(() =>
                {
                    RuleFor(x => x.DenominatorEndDate).Null();
                    RuleFor(x => x.DenominatorEndDateType).Null();
                });
            });

            When(x => x.ConstantRatioOf != null && !(x.TranchesProRate.Equals(TranchesProRate.OnlyOutstanding) || x.TranchesProRate.Equals(TranchesProRate.OnlyNextVestingDate)), () =>
            {
                RuleFor(x => x.ConstantRatioOf)
                    .InclusiveBetween(0, 100);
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
