using Humanizer;

namespace EM.BusinessLogic.Merge.Tags
{
    public class MarketPriceAtAwardWordsTag : MergeTag
    {
        public MarketPriceAtAwardWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            var value = (int)Context.RestrictedAward.Value.MarketPriceAtAward;
            return value.ToWords();
        }
    }
}
