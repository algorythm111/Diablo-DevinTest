using System;
using EM.BusinessLogic.Common.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleActionValidator : AbstractValidator<TerminationRuleAction>
    {
        public TerminationRuleActionValidator(bool isQualificationAction = false)
        {
            RuleFor(x => x.TerminationAction).IsInEnum();

            RuleFor(x => x.GracePeriod)
                .NotNull().GreaterThan(0).When(x => x.GracePeriodUnit.HasValue)
                .Null().When(x => !x.GracePeriodUnit.HasValue || !x.TerminationAction.In(ComplexTerminationAction.Accelerate, ComplexTerminationAction.Forfeit), ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.GracePeriodUnit)
                .NotEqual(CommonDateType.Quarters)
                .NotNull().When(x => x.GracePeriod.HasValue, ApplyConditionTo.CurrentValidator)
                .Null().When(x => !x.GracePeriod.HasValue, ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.OptionExpiration)
                .NotNull().GreaterThan(0).When(x => x.OptionExpirationUnit.HasValue)
                .Null().When(x => !x.OptionExpirationUnit.HasValue, ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.OptionExpirationUnit)
                .NotEqual(CommonDateType.Quarters)
                .NotNull().When(x => x.OptionExpiration.HasValue, ApplyConditionTo.CurrentValidator)
                .Null().When(x => !x.OptionExpiration.HasValue, ApplyConditionTo.CurrentValidator);

            RuleFor(x => x.ProrationSettings).Null().When(x => x.TerminationAction != ComplexTerminationAction.Prorate);
            RuleFor(x => x.ProrationSettings).NotNull().SetValidator(new ProrationSettingsValidator()).When(x => x.TerminationAction == ComplexTerminationAction.Prorate);

            if (isQualificationAction)
            {
                RuleFor(x => x.FlipTerminationReason).NotNull();
            }
            else
            {
                RuleFor(x => x.FlipTerminationReason).Null();
            }
        }
    }
}