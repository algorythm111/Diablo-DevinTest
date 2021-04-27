using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateTag : DateTag
    {
        public GrantDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override DateTime? GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            return date;
        }
    }
}
