using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CurrentDateTag : MergeTag
    {
        public CurrentDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Format(DateTime.Today);
        }
    }
}
