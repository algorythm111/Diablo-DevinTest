namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedCapitalIdNumberTag : MergeTag
    {
        public SeedCapitalIdNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.SeedCapital;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.SeedCapitalIssuance.Value.SeedCapitalIdNumber;
        }
    }
}
