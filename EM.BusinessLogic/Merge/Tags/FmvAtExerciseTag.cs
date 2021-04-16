namespace EM.BusinessLogic.Merge.Tags
{
    public class FmvAtExerciseTag : MergeTag
    {
        public FmvAtExerciseTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return FormatCurrency(Context.OptionExercise.Value.FMVonExerciseDate);
        }
    }
}
