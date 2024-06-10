using FluentValidation;

namespace EM.BusinessLogic.GrantAttribute.Validation
{
    internal class GrantAttributeCreateValidator : AbstractValidator<GrantAttributeToCreate>
    {
        public GrantAttributeCreateValidator()
        {
            Include(x => new GrantAttributeValidator());
        }
    }
}
