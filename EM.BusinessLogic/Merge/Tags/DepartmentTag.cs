namespace EM.BusinessLogic.Merge.Tags
{
    public class DepartmentTag : MergeTag
    {
        public DepartmentTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Department;
        }
    }
}
