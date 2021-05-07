namespace EM.BusinessLogic.Merge.Tags
{
    public class PrincipalIssuedTag : MergeTag
    {
        public PrincipalIssuedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SeedCapital;

        protected override string GetValue(params string[] parameters)
        {
            var value = Context.SeedCapitalIssuance.Value.PrincipalIssued;
            return FormatNumber(value);
        }
    }
}
