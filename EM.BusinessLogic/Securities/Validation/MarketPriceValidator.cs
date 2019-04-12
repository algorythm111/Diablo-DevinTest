using FluentValidation;

namespace EM.BusinessLogic.Securities.Validation
{
    class MarketPriceValidator : AbstractValidator<MarketPrice>
    {
        public MarketPriceValidator()
        {
            RuleFor(x => x.SecurityId).NotEmpty();
            RuleFor(x => x.HighPrice).NotEmpty();
            RuleFor(x => x.LowPrice).NotEmpty();
            RuleFor(x => x.ClosePrice).NotEmpty();
            RuleFor(x => x.PriceDate).NotEmpty();
            RuleFor(x => x.HighPrice).GreaterThanOrEqualTo(x => x.LowPrice);
        }
    }
}
