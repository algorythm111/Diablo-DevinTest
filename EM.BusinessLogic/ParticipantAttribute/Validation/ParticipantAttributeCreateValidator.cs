using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    public class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        public ParticipantAttributeCreateValidator()
        {
            Include(x => new ParticipantAttributeValidator());
        }
    }
}
