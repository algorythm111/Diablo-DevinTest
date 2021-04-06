namespace EM.BusinessLogic.Merge.Tags
{
    public class FmvAtExerciseTag : MergeTag
    {
        public FmvAtExerciseTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.OptionExercise.Value.FMVonExerciseDate.ToString();
        }
    }
}
