using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        private const int StartDisplayOrder = 1;

        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(StartDisplayOrder);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
