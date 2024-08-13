using FluentValidation;

namespace EM.BusinessLogic.GrantAttribute.Validation
{
    public class GrantAttributeUpdateValidator : AbstractValidator<GrantAttributeToUpdate>
    {
        public GrantAttributeUpdateValidator()
        {
            Include(x => new GrantAttributeCreateValidator());

            RuleFor(x => x.Id).GreaterThan(0);
        }
    }
}

