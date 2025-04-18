using FluentValidation;
using System;
using System.Linq;

namespace EM.BusinessLogic.TransactionAttribute.Validation
{
    internal class TransactionAttributeValidator : AbstractValidator<TransactionAttributeBase>
    {
        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;
        private const string InvalidDataTypeMessage = "Invalid Transaction Attribute data type.";

        public TransactionAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .MaximumLength(DescriptionMaxLength);

            RuleFor(x => x.DataTypeId)
                    .IsInEnum()
                    .WithMessage(InvalidDataTypeMessage);
        }
    }
}
