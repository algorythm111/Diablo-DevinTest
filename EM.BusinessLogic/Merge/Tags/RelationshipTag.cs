namespace EM.BusinessLogic.Merge.Tags
{
    public class RelationshipTag : MergeTag
    {
        public RelationshipTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Relationship.ToString();
        }
    }
}
