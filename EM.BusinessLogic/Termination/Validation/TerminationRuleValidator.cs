using FluentValidation;

namespace EM.BusinessLogic.Termination.Validation
{
    public class TerminationRuleValidator : AbstractValidator<TerminationRule>
    {
        public TerminationRuleValidator()
        {
            RuleFor(x => x.TerminationRuleName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.AwardTypes).NotEmpty();
            RuleFor(x => x.Plans).NotEmpty();
            RuleFor(x => x.TerminationReasons).NotEmpty();
        }
    }
}
