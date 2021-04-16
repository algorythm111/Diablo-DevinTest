namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedIssueDateTag : MergeTag
    {
        public SeedIssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.SeedCapitalIssuance.Value.DateIssued;
            return Format(date);
        }
    }
}
