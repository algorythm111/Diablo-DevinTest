using FluentValidation;

namespace EM.BusinessLogic.FxRates.Validation
{
    internal class FxRateCreateValidator : AbstractValidator<FxRateToCreate>
    {
        public FxRateCreateValidator()
        {
            RuleFor(x => x.FromCurrency)
                .NotEmpty()
                .Length(3);
            RuleFor(x => x.ToCurrency)
                .NotEmpty()
                .Length(3);
            RuleFor(x => x.FromCurrency)
                .NotEqual(x => x.ToCurrency);

            Include(x => new FxRateValidator());
        }
    }
}
