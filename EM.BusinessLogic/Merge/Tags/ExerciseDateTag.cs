namespace EM.BusinessLogic.Merge.Tags
{
    public class ExerciseDateTag : MergeTag
    {
        public ExerciseDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Format(Context.OptionExercise.Value.ExerciseDate);
        }
    }
}
