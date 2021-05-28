using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateTag : DateTag
    {
        public GrantDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        protected override DateTime? GetValue(params string[] parameters)
        {
            var date = Context.Award.Value.GrantDate;
            return date;
        }
    }
}
