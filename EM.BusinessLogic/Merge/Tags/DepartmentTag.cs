namespace EM.BusinessLogic.Merge.Tags
{
    public class DepartmentTag : MergeTag
    {
        public DepartmentTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Department;
        }
    }
}
