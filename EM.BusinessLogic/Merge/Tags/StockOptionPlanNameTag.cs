namespace EM.BusinessLogic.Merge.Tags
{
    public class StockOptionPlanNameTag : MergeTag
    {
        public StockOptionPlanNameTag(MergeContext mergeContext)
            : base(mergeContext, "StockOptionPlanName", "PlanName") { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.Award.Value.PlanName;
        }
    }
}
