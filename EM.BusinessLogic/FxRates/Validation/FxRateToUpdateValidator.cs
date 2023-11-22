using FluentValidation;

namespace EM.BusinessLogic.FxRates.Validation
{
    internal class FxRateToUpdateValidator : AbstractValidator<FxRateToUpdate>
    {
        public FxRateToUpdateValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);

            Include(x => new FxRateValidator());
        }
    }
}
