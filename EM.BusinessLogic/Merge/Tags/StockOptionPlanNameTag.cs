using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class StockOptionPlanNameTag : StringTag
    {
        public StockOptionPlanNameTag(MergeContext mergeContext)
            : base(mergeContext, "StockOptionPlanName", "PlanName") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.PlanName;
        }
    }
}
