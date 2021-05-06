namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardWordsTag : MergeTag
    {
        private readonly MarketPriceAtAwardTag marketPriceAtAwardTag;

        public MarketPriceAtAwardWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            marketPriceAtAwardTag = new MarketPriceAtAwardTag(Context);
        }

        public override TagClass TagClass => TagClass.Award;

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
