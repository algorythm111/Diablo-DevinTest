namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedCapitalIdNumberTag : MergeTag
    {
        public SeedCapitalIdNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.SeedCapitalIssuance.Value.SeedCapitalIdNumber;
        }
    }
}
