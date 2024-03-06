using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeValidator : AbstractValidator<ParticipantAttributeBase>
    {
        private readonly string[] _booleanData = new[] { "Y", "N" };

        public ParticipantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotNull()
                    .NotEmpty()
                    .Length(50);

            RuleFor(x => x.Description)
                .NotNull()
                .NotEmpty()
                .Length(100);

            RuleFor(x => x.IsTracked)
                .NotNull()
                .NotEmpty()
                .Length(1)
                .Custom((isTracked, context) =>
                {
                    if (!_booleanData.Contains(isTracked))
                    {
                        context.AddFailure("Tracked must be either Y or N ");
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
                        context.AddFailure("Security Matrix must be either Y or N ");
                    }
                });
        }
    }
}
