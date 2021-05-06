namespace EM.BusinessLogic.Merge.Tags
{
    public class SeedIssueDateTag : MergeTag
    {
        public SeedIssueDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.SeedCapital;

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.SeedCapitalIssuance.Value.DateIssued;
            return Format(date);
        }
    }
}
