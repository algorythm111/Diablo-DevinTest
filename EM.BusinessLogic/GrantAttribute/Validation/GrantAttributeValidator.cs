using FluentValidation;
using System;
using System.Linq;

namespace EM.BusinessLogic.GrantAttribute.Validation
{

    internal class GrantAttributeValidator : AbstractValidator<GrantAttributeBase>
    {
        private const string InvalidDisable = "Disable value must be either Y or N.";

        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;

        private readonly string[] _booleanData = new[] { "Y", "N" };

        public GrantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotNull()
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .MaximumLength(DescriptionMaxLength);

            RuleFor(x => x.Disable)
                .NotNull()
                .NotEmpty()
                .Length(1)
                .Custom((disable, context) =>
                {
                    if (!_booleanData.Contains(disable))
                    {
                        context.AddFailure(InvalidDisable);
                    }
                });
        }
    }
}
