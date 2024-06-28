using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Validation;
using FluentValidation;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeMappingValidator : AbstractValidator<ParticipantAttributeMappingCreate>
    {
        private const int ValueMaxLength = 100;
        private const string InvalidValueMessage = "Invalid Participant Attribute.";
        private const string InvalidAsOfDate = "Invalid AsOfDate.";
        private const string duplicateAttributeValue = "Value is already present for that date {0}";

        public ParticipantAttributeMappingValidator(IEquityHolderValidationRepository validationRepo, EquityHolder equityholder)
        {
            RuleFor(x => x.AttributeId)
                .GreaterThan(0).WithMessage(InvalidValueMessage);

            RuleFor(x => x.Value)
                .MaximumLength(ValueMaxLength);

            RuleFor(x => x.AsOfDate)
                .NotEmpty().When(x => validationRepo.IsTrackedEntity(x.AttributeId) && !string.IsNullOrWhiteSpace(x.Value))
                .WithMessage(InvalidAsOfDate);

            RuleFor(x => x)
              .Custom((e, context) => {
                  if(e.AsOfDate.HasValue)
                  {
                      var isError = validationRepo.IsValueAvailableForSameDate(e.AttributeId, e.AsOfDate, equityholder.Id, e.Value);
                      if (isError)
                      {
                          context.AddFailure(string.Format(duplicateAttributeValue, e.AsOfDate?.ToString("MM/dd/yyyy")));
                      }
                  }
                  
               });

        }
    }
}
