using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedCapitalIdNumberTag : StringTag
    {
        public SeedCapitalIdNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SeedCapital;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.SeedCapitalIssuance.Value.SeedCapitalIdNumber;
        }
    }
}
