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

            RuleFor(x => x.HighRate)
                .GreaterThanOrEqualTo(x => x.LowRate);
            RuleFor(x => x.HighRate)
                .GreaterThanOrEqualTo(x => x.OpeningRate);
            RuleFor(x => x.HighRate)
                .GreaterThanOrEqualTo(x => x.ClosingRate);
            RuleFor(x => x.HighRate)
                .GreaterThanOrEqualTo(x => x.AverageRate);
            RuleFor(x => x.SpecialRate.Value)
                .LessThanOrEqualTo(x => x.HighRate)
                .When(x => x.SpecialRate.HasValue);

            RuleFor(x => x.LowRate)
                .LessThanOrEqualTo(x => x.HighRate);
            RuleFor(x => x.LowRate)
                .LessThanOrEqualTo(x => x.OpeningRate);
            RuleFor(x => x.LowRate)
                .LessThanOrEqualTo(x => x.ClosingRate);
            RuleFor(x => x.LowRate)
                .GreaterThanOrEqualTo(x => x.AverageRate);
            RuleFor(x => x.SpecialRate.Value)
                .GreaterThanOrEqualTo(x => x.LowRate)
                .When(x => x.SpecialRate.HasValue);
        }
    }
}
