namespace EM.BusinessLogic.Merge.Tags
{
    public class TotalCostTag : MergeTag
    {
        public TotalCostTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.OptionExercise;
        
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
