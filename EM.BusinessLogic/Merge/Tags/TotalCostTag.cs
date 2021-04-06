namespace EM.BusinessLogic.Merge.Tags
{
    public class TotalCostTag : MergeTag
    {
        public TotalCostTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.OptionExercise.Value?.TotalExerciseCost?.ToString();
        }
    }
}
