using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ForfeiturePercentageValidator : AbstractValidator<ForfeiturePercentage>
    {
        private const string INVALID_FORFEITURE_METHOD_MESSAGE = "Invalid Forfeiture Method.";
        public ForfeiturePercentageValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.ForfeitureExperiencePercentage).NotNull();
            RuleFor(x => x.ForfeitureMethod)
                .IsInEnum()
                .WithMessage(INVALID_FORFEITURE_METHOD_MESSAGE); ;
        }
    }
}
