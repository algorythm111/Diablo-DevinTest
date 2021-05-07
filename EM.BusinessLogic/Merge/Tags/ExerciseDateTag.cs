namespace EM.BusinessLogic.Merge.Tags
{
    public class ExerciseDateTag : MergeTag
    {
        public ExerciseDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.OptionExercise;

        protected override string GetValue(params string[] parameters)
        {
            return Format(Context.OptionExercise.Value.ExerciseDate);
        }
    }
}
