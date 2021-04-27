using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkStateTag : StringTag
    {
        public WorkStateTag(MergeContext mergeContext)
            : base(mergeContext, "WorkState", "WorkStateOrProv") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.State;
        }
    }
}
