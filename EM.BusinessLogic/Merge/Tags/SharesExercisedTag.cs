namespace EM.BusinessLogic.Merge.Tags
{
    public class SharesExercisedTag : MergeTag
    {
        public SharesExercisedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            decimal value = Context.StockOption.Value.ExercisedShares;
            return FormatNumber(value);
        }
    }
}
