using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        private const int SourceMaxLength = 10;
        private const int StartDisplayOrder = 1;

        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(StartDisplayOrder);

            RuleFor(x => x.Source)
                .NotNull()
                .NotEmpty()
                .MaximumLength(SourceMaxLength);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
