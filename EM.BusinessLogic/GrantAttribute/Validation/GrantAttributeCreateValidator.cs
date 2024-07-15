using FluentValidation;

namespace EM.BusinessLogic.GrantAttribute.Validation
{
    public class GrantAttributeCreateValidator : AbstractValidator<GrantAttributeToCreate>
    {
        public GrantAttributeCreateValidator()
        {
            Include(x => new GrantAttributeValidator());
        }
    }
}
