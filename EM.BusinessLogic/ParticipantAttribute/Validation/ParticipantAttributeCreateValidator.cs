using FluentValidation;
using System.Linq;

namespace EM.BusinessLogic.ParticipantAttribute.Validation
{
    internal class ParticipantAttributeCreateValidator : AbstractValidator<ParticipantAttributeToCreate>
    {
        private const string InvalidTracked = "Tracked value must be either Y or N.";
        private const int StartDisplayOrder = 1;
        private readonly string[] _booleanData = new[] { "Y", "N" };
        
        public ParticipantAttributeCreateValidator()
        {
            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(StartDisplayOrder);

            RuleFor(x => x.IsTracked)
                .NotNull()
                .NotEmpty()
                .Length(1)
                .Custom((isTracked, context) =>
                {
                    if (!_booleanData.Contains(isTracked))
                    {
                        context.AddFailure(InvalidTracked);
                    }
                });

            Include(x => new ParticipantAttributeValidator());
        }
    }
}
