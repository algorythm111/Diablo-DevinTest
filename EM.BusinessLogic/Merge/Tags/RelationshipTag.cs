namespace EM.BusinessLogic.Merge.Tags
{
    public class RelationshipTag : MergeTag
    {
        public RelationshipTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Relationship.ToString();
        }
    }
}
