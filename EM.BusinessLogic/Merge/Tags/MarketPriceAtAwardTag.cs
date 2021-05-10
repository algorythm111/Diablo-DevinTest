using EM.BusinessLogic.Merge.Abstractions;
using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardTag : CurrencyTag
    {
        public MarketPriceAtAwardTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        public decimal? GetMarketPriceAtAward()
        {
            var award = Context.Award.Value;

            if (award is IStockOption stockOption)
            {
                return stockOption.MarketPriceAtAward;
            }

            if (award is IRestrictedAward restrictedAward)
            {
                return restrictedAward.MarketPriceAtAward;
            }

            return null;
        }

        protected override decimal? GetValue(params string[] parameters)
        {
            return GetMarketPriceAtAward();
        }
    }
}
