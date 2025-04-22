using EM.BusinessLogic.Common.Enums;
using FluentValidation;
using System;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleValidator : AbstractValidator<TerminationRule>
    {
        public TerminationRuleValidator()
        {
            RuleFor(x => x.AwardTypes).NotEmpty();
            RuleFor(x => x.Plans).NotEmpty();
            RuleFor(x => x.TerminationReason).NotEmpty();
            RuleFor(x => x.TerminationAction).NotEmpty().Length(1);
            RuleFor(x => x.Qualifications.Count).InclusiveBetween(0, 3).When(x => x.Qualifications != null);
            RuleFor(x => x.ProrationSettings).Null().When(x => x.TerminationAction != "7");
            RuleFor(x => x.ProrationSettings).NotNull().SetValidator(new ProrationSettingsValidator()).When(x => x.TerminationAction == "7");
            RuleForEach(x => x.Qualifications).SetValidator(new QualificationValidator());

            When(x => x.TerminationAction.In(StringComparer.OrdinalIgnoreCase, new[] { "A", "F" }),
                () => RuleFor(x => x.GracePeriod).Must(period => period == null || period.Value >= 0))
                    .Otherwise(() => RuleFor(x => x.GracePeriod).Null());

            When(x => x.GracePeriod == null, () => RuleFor(x => x.GracePeriodUnit).Null())
                .Otherwise(() => RuleFor(x => x.GracePeriodUnit).IsInEnum().NotEqual(CommonDateType.Quarters));
        }
    }
}