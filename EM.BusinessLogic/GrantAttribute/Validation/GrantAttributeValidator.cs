using FluentValidation;
using System;
using System.Linq;

namespace EM.BusinessLogic.GrantAttribute.Validation
{

    internal class GrantAttributeValidator : AbstractValidator<GrantAttributeBase>
    {
        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;
        private const string InvalidValueTypeMessage = "Invalid Grant Attribute data type.";

        public GrantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .MaximumLength(DescriptionMaxLength);

            RuleFor(x => x.DataTypeId)
                    .IsInEnum()
                    .WithMessage(InvalidValueTypeMessage);
        }
    }
}
