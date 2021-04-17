namespace EM.BusinessLogic.Merge.Tags
{
    public class SectionTag : MergeTag
    {
        public SectionTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Section;
        }
    }
}
