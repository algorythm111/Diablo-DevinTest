using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeHistoryValidator : AbstractValidator<ParticipantAttributeHistoryToUpdate>
    {
        private const string DuplicateParticipantAttributeValue = "Duplicate Participant Attribute value is not allowed.";
        public ParticipantAttributeHistoryValidator()
        {
            RuleFor(r => r.Histories)
              .Must(m => m.GroupBy(g => g.Value).Any(g => g.Count() == 1))
              .WithMessage(DuplicateParticipantAttributeValue)
              .ForEach(x => x
                  .SetValidator(new ParticipantAttributeHistoriesValidator()));
        }

        private sealed class ParticipantAttributeHistoriesValidator : AbstractValidator<ParticipantAttributeHistoryToUpdate.History>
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
