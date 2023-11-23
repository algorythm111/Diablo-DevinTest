using FluentValidation;

namespace EM.BusinessLogic.FxRates.Validation
{
    internal class FxRateToUpdateValidator : AbstractValidator<FxRateToUpdate>
    {
        public FxRateToUpdateValidator()
        {
            Include(x => new FxRateValidator());
        }
    }
}
