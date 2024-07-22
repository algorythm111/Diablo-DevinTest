using FluentValidation;

namespace EM.BusinessLogic.EquityHolderAttribute.Validation
{
    internal class EquityHolderAttributeMappingValidator : AbstractValidator<EquityHolderAttributeMappingCreate>
    {
        private const int ValueMaxLength = 100;
        private const string InvalidValueMessage = "Invalid Participant Attribute.";

        public EquityHolderAttributeMappingValidator()
        {
            RuleFor(x => x.AttributeId)
                .GreaterThan(0).WithMessage(InvalidValueMessage);

            RuleFor(x => x.Value)
                .MaximumLength(ValueMaxLength);
        }
    }
}