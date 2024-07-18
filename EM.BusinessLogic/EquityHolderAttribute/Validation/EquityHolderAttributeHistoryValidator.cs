using FluentValidation;

namespace EM.BusinessLogic.EquityHolderAttribute.Validation
{
    public class EquityHolderAttributeHistoryValidator : AbstractValidator<EquityHolderAttributeHistoryToUpdate>
    {
        public EquityHolderAttributeHistoryValidator()
        {
            RuleForEach(x => x.Histories)
              .SetValidator(new ParticipantAttributeHistoriesValidator());
        }

        private sealed class ParticipantAttributeHistoriesValidator : AbstractValidator<EquityHolderAttributeHistoryValueToUpdate>
        {
            private const int ValueMaxLength = 100;
            private const string InvalidIdMessage = "Invalid Participant Attribute mapping history.";
            private const string InvalidValueMessage = "Invalid Participant Attribute value.";
            private const string InvalidValueTypeMessage = "Invalid Participant Attribute value type.";

            public ParticipantAttributeHistoriesValidator()
            {
                RuleFor(x => x.Id)
                    .GreaterThanOrEqualTo(0).WithMessage(InvalidIdMessage);

                RuleFor(x => x.MappingId)
                    .GreaterThan(0).WithMessage(InvalidIdMessage);

                RuleFor(x => x.Value)
                    .NotEmpty()
                    .MaximumLength(ValueMaxLength)
                    .WithMessage(InvalidValueMessage);

                RuleFor(x => x.ValueType)
                    .IsInEnum()
                    .WithMessage(InvalidValueTypeMessage);
            }
        }
    }
}
