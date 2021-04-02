namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardTag : MergeTag
    {
        public MarketPriceAtAwardTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return this.Context.RestrictedAward.Value.MarketPriceAtAward.ToString();
        }
    }
}
