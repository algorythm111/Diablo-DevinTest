using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    public class MarketPriceValidator : AbstractValidator<MarketPrice>
    {
        public MarketPriceValidator()
        {
            RuleFor(x => x.HighPrice).NotEmpty().PrecisionScale(18, 6, false).GreaterThanOrEqualTo(x => x.LowPrice);
            RuleFor(x => x.LowPrice).NotEmpty().PrecisionScale(18, 6, false);
            RuleFor(x => x.ClosePrice).NotEmpty().PrecisionScale(18, 6, false);
            RuleFor(x => x.PriceDate).NotEmpty();
        }
    }
}   
