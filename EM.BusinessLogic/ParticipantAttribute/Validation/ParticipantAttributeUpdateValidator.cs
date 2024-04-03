using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeUpdateValidator : AbstractValidator<ParticipantAttributeToUpdate>
    {
        public ParticipantAttributeUpdateValidator()
        {
            Include(x => new ParticipantAttributeValidator());
        }
    }
}
