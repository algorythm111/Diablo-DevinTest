using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Plans.Validation
{
    public class GrantNamingRuleValidator : AbstractValidator<GrantNamingRule>
    {
        public GrantNamingRuleValidator(IStockIncentivePlanValidationRepository repo, int planId)
        {
            RuleFor(x => x.Prefix).Length(0, 5);
            RuleFor(x => x.Suffix).Length(0, 5);
            RuleFor(x => x.NextNumber).GreaterThanOrEqualTo(0);
            RuleFor(x => x.NextNumber).Must(x => !repo.IsDuplicateGrantNumber(x?.ToString()??string.Empty, planId)).When(x=>x.NextNumber.HasValue).WithMessage(x=> $"Grant Number {x.NextNumber} is already in use. Please enter a different number.");
        }
    }
}
