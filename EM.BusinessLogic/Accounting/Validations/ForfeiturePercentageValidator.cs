using EM.BusinessLogic.Accounting.ValuationAssumptions;
using FluentValidation;

namespace EM.BusinessLogic.Accounting.Validations
{
    public class ForfeiturePercentageValidator : AbstractValidator<ForfeiturePercentage>
    {
        public ForfeiturePercentageValidator()
        {
            RuleFor(x => x.AsOfDate).NotEmpty();
            RuleFor(x => x.ForfeitureExperiencePercentage).NotNull();
        }
    }
}
