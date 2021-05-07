namespace EM.BusinessLogic.Merge.Tags
{
    public class SectionTag : MergeTag
    {
        public SectionTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Section;
        }
    }
}
