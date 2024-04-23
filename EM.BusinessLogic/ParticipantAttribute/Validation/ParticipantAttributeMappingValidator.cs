using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeMappingValidator : AbstractValidator<ParticipantAttributeMappingCreate>
    {
        private const int ValueMaxLength = 100;
        private const string InvalidValueMessage = "Invalid Participant Attribute.";
        private const string InvalidAsOfDate = "Invalid AsOfDate.";

        public ParticipantAttributeMappingValidator(IEquityHolderValidationRepository validationRepo)
        {
            RuleFor(x => x.AttributeId)
                .GreaterThan(0).WithMessage(InvalidValueMessage);

            RuleFor(x => x.Value)
                .MaximumLength(ValueMaxLength);

            RuleFor(x => x.AsOfDate)
                .NotEmpty().When(x => validationRepo.IsTrackedEntity(x.AttributeId) && !string.IsNullOrWhiteSpace(x.Value))
                .WithMessage(InvalidAsOfDate);


        }
    }
}
