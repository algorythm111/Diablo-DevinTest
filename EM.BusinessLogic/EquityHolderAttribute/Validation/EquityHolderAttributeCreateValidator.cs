using FluentValidation;

namespace EM.BusinessLogic.EquityHolderAttribute.Validation
{
    public class EquityHolderAttributeCreateValidator : AbstractValidator<EquityHolderAttributeToCreate>
    {
        public EquityHolderAttributeCreateValidator()
        {
            Include(x => new EquityHolderAttributeValidator());
        }
    }
}
