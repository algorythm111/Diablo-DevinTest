namespace EM.BusinessLogic.Merge.Tags
{
    public class HireDateTag : MergeTag
    {
        public HireDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.EquityHolderCompanyInfo.HireDate;
            return Format(date);
        }
    }
}
