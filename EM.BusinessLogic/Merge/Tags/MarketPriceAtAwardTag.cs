using EM.BusinessLogic.Awards;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardTag : MergeTag
    {
        public MarketPriceAtAwardTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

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

        protected override string GetValue(params string[] parameters)
        {
            var marketPriceAtAward = GetMarketPriceAtAward();

            if (marketPriceAtAward.HasValue)
            {
                return FormatCurrency(marketPriceAtAward.Value);
            }

            return null;
        }
    }
}
