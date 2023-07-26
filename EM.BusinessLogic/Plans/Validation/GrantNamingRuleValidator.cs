using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class GrantNamingRuleValidator : AbstractValidator<GrantNamingRule>
    {
        public GrantNamingRuleValidator()
        {
            RuleFor(x => x.Prefix).Length(0, 5);
            RuleFor(x => x.Suffix).Length(0, 5);
            RuleFor(x => x.NextNumber).GreaterThanOrEqualTo(0);
        }
    }
}
