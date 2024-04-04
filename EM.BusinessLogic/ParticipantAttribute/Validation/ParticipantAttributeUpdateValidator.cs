using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeUpdateValidator : AbstractValidator<ParticipantAttributeToUpdate>
    {
        public ParticipantAttributeUpdateValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            Include(x => new ParticipantAttributeValidator());
        }
    }
}
