using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        private const int StartDisplayOrder = 1;
        private const int CompleteDisplayOrder = 150;
        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(StartDisplayOrder)
                .LessThanOrEqualTo(CompleteDisplayOrder);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
