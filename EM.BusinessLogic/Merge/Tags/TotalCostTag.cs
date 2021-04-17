namespace EM.BusinessLogic.Merge.Tags
{
    public class TotalCostTag : MergeTag
    {
        public TotalCostTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            decimal? totalExerciseCost = Context.OptionExercise.Value.TotalExerciseCost;

            if (totalExerciseCost.HasValue)
            {
                return FormatCurrency(totalExerciseCost.Value);
            }

            return null;
        }
    }
}
