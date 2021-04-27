namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardWordsTag : StringTag
    {
        private readonly MarketPriceAtAwardTag marketPriceAtAwardTag;

        public MarketPriceAtAwardWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            marketPriceAtAwardTag = new MarketPriceAtAwardTag(Context);
        }

        protected override string GetValue(params string[] parameters)
        {
            var price = marketPriceAtAwardTag.GetMarketPriceAtAward();

            if (price.HasValue)
            {
                return new ToWordsConverter().Convert(price.Value);
            }

            return null;
        }
    }
}
