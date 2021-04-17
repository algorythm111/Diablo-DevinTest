namespace EM.BusinessLogic.Merge.Tags
{
    public class SubsidiaryTag : MergeTag
    {
        public SubsidiaryTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Subsidiary;
        }
    }
}
