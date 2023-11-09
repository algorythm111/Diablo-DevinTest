using FluentValidation;

namespace EM.BusinessLogic.FxRates.Validation
{
    class FxRateToUpdateValidator : AbstractValidator<FxRateToUpdate>
    {
        public FxRateToUpdateValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0);
            RuleFor(x => x.CompanyId)
                .GreaterThan(0);
        }
    }
}
