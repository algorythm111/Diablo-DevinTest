using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class ExerciseDateTag : DateTag
    {
        public ExerciseDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override DateTime? GetValue(params string[] parameters)
        {
            return Context.OptionExercise.Value.ExerciseDate;
        }
    }
}
