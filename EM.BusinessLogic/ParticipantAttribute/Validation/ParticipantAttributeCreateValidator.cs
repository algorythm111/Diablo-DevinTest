using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        private const string InvalidCode = "Invalid PA Code.";
        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.Code)
                .NotNull()
                .NotEmpty()
                .Length(6)
                .WithMessage(InvalidCode)
                .Custom((code, context) =>
                {
                    if (!code.StartsWith("PA_"))
                    {
                        context.AddFailure(InvalidCode);
                        return;
                    }
                    var codes = code.Split('_');
                    if (int.TryParse(codes[1], out var codeNumber) && !Enumerable.Range(1, 150).Contains(codeNumber))
                    {
                        context.AddFailure(InvalidCode);
                    }
                });

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(1)
                .LessThanOrEqualTo(150);

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
