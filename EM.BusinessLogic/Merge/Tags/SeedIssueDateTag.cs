using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedIssueDateTag : DateTag
    {
        public SeedIssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SeedCapital;

        protected override DateTime? GetValue(params string[] parameters)
        {
            var date = Context.SeedCapitalIssuance.Value.DateIssued;
            return date;
        }
    }
}
