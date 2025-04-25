using System;
using EM.BusinessLogic.Common.Enums;
using FluentValidation;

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

            RuleFor(x => x.GracePeriodUnit).NotEqual(CommonDateType.Quarters);

            When(x => x.TerminationAction.In(StringComparer.OrdinalIgnoreCase, new[] { "A", "F" }),
                () =>
                {
                    RuleFor(x => x.GracePeriod).Must(period => period == null || period.Value > 0);
                    RuleFor(x => x.GracePeriodUnit).NotNull().When(x => x.GracePeriod.HasValue);
                })
                    .Otherwise(() =>
                    {
                        RuleFor(x => x.GracePeriod).Null();
                        RuleFor(x => x.GracePeriodUnit).Null();
                    });
        }
    }
}