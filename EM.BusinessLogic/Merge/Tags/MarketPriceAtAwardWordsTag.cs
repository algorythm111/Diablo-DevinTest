namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardWordsTag : MergeTag
    {
        public MarketPriceAtAwardWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            decimal value = Context.RestrictedAward.Value.MarketPriceAtAward;
            return new ToWordsConverter().Convert(value);
        }
    }
}
