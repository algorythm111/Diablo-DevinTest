using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeValidator : AbstractValidator<ParticipantAttributeBase>
    {
        private const int NameMaxLength = 50;
        private const int DescriptionMaxLength = 100;

        public ParticipantAttributeValidator()
        {
            RuleFor(x => x.Name)
                    .NotEmpty()
                    .MaximumLength(NameMaxLength);

            RuleFor(x => x.Description)
                .MaximumLength(DescriptionMaxLength);
        }
    }
}
