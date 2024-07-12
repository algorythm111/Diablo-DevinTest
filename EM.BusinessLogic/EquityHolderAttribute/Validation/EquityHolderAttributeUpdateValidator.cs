using FluentValidation;

namespace EM.BusinessLogic.EquityHolderAttribute.Validation
{
    public class EquityHolderAttributeUpdateValidator : AbstractValidator<EquityHolderAttributeToUpdate>
    {
        public EquityHolderAttributeUpdateValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            Include(x => new EquityHolderAttributeValidator());
        }
    }
}
