using EM.Utilities.Extensions;
using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class MarketPriceValidator : AbstractValidator<MarketPrice>
    {
        public MarketPriceValidator()
        {
            RuleFor(x => x.SecurityId).NotEmpty();
            RuleFor(x => x.HighPrice).NotEmpty().PrecisionScale(18, 6, false);
            RuleFor(x => x.LowPrice).NotEmpty().PrecisionScale(18, 6, false);
            RuleFor(x => x.ClosePrice).NotEmpty().PrecisionScale(18, 6, false);
            RuleFor(x => x.PriceDate).NotEmpty();
            RuleFor(x => x.HighPrice).GreaterThanOrEqualTo(x => x.LowPrice);
        }
    }
}   
