using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.Code)
                .NotNull()
                .NotEmpty()
                .Length(3);

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(150);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
