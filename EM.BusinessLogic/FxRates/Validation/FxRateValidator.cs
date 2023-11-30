using FluentValidation;

namespace EM.BusinessLogic.FxRates.Validation
{
    internal class FxRateValidator : AbstractValidator<FxRateBase>
    {
        public FxRateValidator()
        {
            RuleFor(x => x.HighRate)
                .GreaterThanOrEqualTo(0)
                .GreaterThanOrEqualTo(x => x.LowRate)
                .GreaterThanOrEqualTo(x => x.OpeningRate)
                .GreaterThanOrEqualTo(x => x.ClosingRate)
                .GreaterThanOrEqualTo(x => x.AverageRate);

            RuleFor(x => x.LowRate)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(x => x.HighRate)
                .LessThanOrEqualTo(x => x.OpeningRate)
                .LessThanOrEqualTo(x => x.ClosingRate)
                .LessThanOrEqualTo(x => x.AverageRate);

            RuleFor(x => x.SpecialRate.Value)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(x => x.HighRate)
                .GreaterThanOrEqualTo(x => x.LowRate)
                .When(x => x.SpecialRate.HasValue);

            RuleFor(x => x.AverageRate)
                .GreaterThanOrEqualTo(0);
            RuleFor(x => x.OpeningRate)
                .GreaterThanOrEqualTo(0);
            RuleFor(x => x.ClosingRate)
                .GreaterThanOrEqualTo(0);

        }
    }
}
