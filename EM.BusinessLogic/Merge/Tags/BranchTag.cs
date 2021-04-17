namespace EM.BusinessLogic.Merge.Tags
{
    public class BranchTag : MergeTag
    {
        public BranchTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Branch;
        }
    }
}
