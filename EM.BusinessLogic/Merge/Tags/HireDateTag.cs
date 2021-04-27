namespace EM.BusinessLogic.Merge.Tags
{
    public class HireDateTag : StringTag
    {
        public HireDateTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.EquityHolder.Value.EquityHolderCompanyInfo.HireDate;
            return Format(date);
        }
    }
}
