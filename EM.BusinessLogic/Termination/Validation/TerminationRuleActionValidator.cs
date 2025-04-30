using System;
using System.Linq;
using EM.BusinessLogic.Common.Enums;
using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleActionValidator : AbstractValidator<TerminationRuleAction>
    {
        public TerminationRuleActionValidator()
        {
            RuleFor(x => x.TerminationAction).NotEmpty().Length(1).Must(x => x.All(c => char.IsUpper(c) || char.IsNumber(c)));

            RuleFor(x => x.GracePeriod)
                .NotNull().GreaterThan(0).When(x => x.GracePeriodUnit.HasValue)
                .Null().When(x => !x.GracePeriodUnit.HasValue || !x.TerminationAction.In("A", "F"), ApplyConditionTo.CurrentValidator);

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

            RuleFor(x => x.ProrationSettings).Null().When(x => x.TerminationAction != "7");
            // RuleFor(x => x.ProrationSettings).NotNull().SetValidator(new ProrationSettingsValidator()).When(x => x.TerminationAction == "7");
        }
    }
}