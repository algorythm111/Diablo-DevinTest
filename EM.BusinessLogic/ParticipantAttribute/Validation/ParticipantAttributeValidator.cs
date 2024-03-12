using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeValidator : AbstractValidator<ParticipantAttributeBase>
    {
        private const string InvalidTracked = "Tracked value must be either Y or N.";
        private const string InvalidSecurityMatrix = "Security Matrix value must be either Y or N.";
        private const string InvalidDisable = "Disable value must be either Y or N.";

        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;

        private readonly string[] _booleanData = new[] { "Y", "N" };

        public ParticipantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotNull()
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .NotNull()
                .NotEmpty()
                .MaximumLength(DescriptionMaxLength);

            RuleFor(x => x.IsTracked)
                .NotNull()
                .NotEmpty()
                .Length(1)
                .Custom((isTracked, context) =>
                {
                    if (!_booleanData.Contains(isTracked))
                    {
                        context.AddFailure(InvalidTracked);
                    }
                });

            RuleFor(x => x.SecurityMatrixEnabled)
                .NotNull()
                .NotEmpty()
                .Length(1)
                .Custom((securityMatrix, context) =>
                {
                    if (!_booleanData.Contains(securityMatrix))
                    {
                        context.AddFailure(InvalidSecurityMatrix);
                    }
                });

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
