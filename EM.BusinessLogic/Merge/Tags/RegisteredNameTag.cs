using EM.BusinessLogic.Merge.Abstractions;
using System;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RegisteredNameTag : StringTag
    {
        public RegisteredNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SeedCapital;

        protected override string GetValue(params string[] parameters)
        {
            return Context.SeedCapitalIssuance.Value.RegisteredName;
        }
    }
}
