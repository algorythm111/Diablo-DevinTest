using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        public ParticipantAttributeCreateValidator()
        {
            Include(x => new ParticipantAttributeValidator());
        }
    }
}
