using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CurrentDateTag : DateTag
    {
        public CurrentDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override DateTime? GetValue(params string[] parameters)
        {
            return DateTime.Today;
        }
    }
}
