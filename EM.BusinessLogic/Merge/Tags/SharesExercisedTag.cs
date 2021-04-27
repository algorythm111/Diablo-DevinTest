namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesExercisedTag : StringTag
    {
        public SharesExercisedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            decimal value = Context.StockOption.Value.ExercisedShares;
            return FormatNumber(value);
        }
    }
}
