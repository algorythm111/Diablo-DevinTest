using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesExercisedTag : NumberTag
    {
        public SharesExercisedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;
        
        protected override decimal? GetValue(params string[] parameters)
        {
            decimal value = Context.StockOption.Value.ExercisedShares;
            return value;
        }
    }
}
