using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeValidator : AbstractValidator<ParticipantAttributeBase>
    {
        private const string InvalidTracked = "Tracked value must be either Y or N.";
        private const string InvalidSecurityMatrix = "Security Matrix value must be either Y or N.";

        private readonly string[] _booleanData = new[] { "Y", "N" };

        public ParticipantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotNull()
                    .NotEmpty()
                    .MaximumLength(50);

            RuleFor(x => x.Description)
                .NotNull()
                .NotEmpty()
                .MaximumLength(100);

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
        }
    }
}
