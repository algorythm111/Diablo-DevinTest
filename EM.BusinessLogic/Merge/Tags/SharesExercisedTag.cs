namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesExercisedTag : MergeTag
    {
        public SharesExercisedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.StockOption.Value?.ExercisedShares.ToString();
        }
    }
}
