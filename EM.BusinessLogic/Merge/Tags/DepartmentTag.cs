using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class DepartmentTag : StringTag
    {
        public DepartmentTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCompanyInfo.Department;
        }
    }
}
