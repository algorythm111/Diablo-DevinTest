namespace EM.BusinessLogic.Merge.Tags
{
    public class TotalCostTag : StringTag
    {
        public TotalCostTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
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
