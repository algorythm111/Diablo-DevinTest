namespace EM.BusinessLogic.Merge.Tags
{
    public class TitleTag : MergeTag
    {
        public TitleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Title;
        }
    }
}
