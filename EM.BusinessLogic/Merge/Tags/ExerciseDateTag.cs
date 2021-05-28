using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class ExerciseDateTag : DateTag
    {
        public ExerciseDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.OptionExercise;

        protected override DateTime? GetValue(params string[] parameters)
        {
            return Context.OptionExercise.Value.ExerciseDate;
        }
    }
}
