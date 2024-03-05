using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .Length(3);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
