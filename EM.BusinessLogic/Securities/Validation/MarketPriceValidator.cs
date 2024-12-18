using EM.Utilities.Extensions;
using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class MarketPriceValidator : AbstractValidator<MarketPrice>
    {
        public MarketPriceValidator()
        {
            RuleFor(x => x.SecurityId).NotEmpty();
            RuleFor(x => x.HighPrice).NotEmpty();
            RuleFor(x => x.HighPrice).PrecisionScale(18, 6, false)
                                     .WithMessage("The lenght of the High Price value must not exceed 19 characters, including the decimal separator(12 digits before the decimal point and 6 digits after the point)");

            RuleFor(x => x.LowPrice).NotEmpty();
            RuleFor(x => x.LowPrice).PrecisionScale(18, 6, false)
                                    .WithMessage("The lenght of the Low Price value must not exceed 19 characters, including the decimal separator(12 digits before the decimal point and 6 digits after the point)");
            RuleFor(x => x.ClosePrice).NotEmpty();
            RuleFor(x => x.ClosePrice).PrecisionScale(18, 6, false)
                                    .WithMessage("The lenght of the Close Price value must not exceed 19 characters, including the decimal separator(12 digits before the decimal point and 6 digits after the point)");
            RuleFor(x => x.PriceDate).NotEmpty();
            RuleFor(x => x.HighPrice).GreaterThanOrEqualTo(x => x.LowPrice);
        }
    }
}
