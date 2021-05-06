namespace EM.BusinessLogic.Merge.Tags
{
    public class TitleTag : MergeTag
    {
        public TitleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Title;
        }
    }
}
