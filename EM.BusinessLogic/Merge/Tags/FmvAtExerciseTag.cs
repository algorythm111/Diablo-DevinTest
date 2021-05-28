using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class FmvAtExerciseTag : CurrencyTag
    {
        public FmvAtExerciseTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.OptionExercise;

        protected override decimal? GetValue(params string[] parameters)
        {
            return Context.OptionExercise.Value.FMVonExerciseDate;
        }
    }
}
