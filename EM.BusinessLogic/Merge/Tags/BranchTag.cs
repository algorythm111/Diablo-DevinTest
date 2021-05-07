namespace EM.BusinessLogic.Merge.Tags
{
    public class BranchTag : MergeTag
    {
        public BranchTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Branch;
        }
    }
}
