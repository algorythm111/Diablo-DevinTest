namespace EM.BusinessLogic.Merge.Tags
{
    public class ExerciseDateTag : StringTag
    {
        public ExerciseDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.OptionExercise.Value.ExerciseDate);
        }
    }
}
