using FluentValidation;

namespace EM.BusinessLogic.EquityHolderAttribute.Validation
{
    internal class EquityHolderAttributeValidator : AbstractValidator<EquityHolderAttributeBase>
    {
        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;

        public EquityHolderAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .MaximumLength(DescriptionMaxLength);
        }
    }
}
