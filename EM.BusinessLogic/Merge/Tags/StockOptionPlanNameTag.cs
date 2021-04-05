namespace EM.BusinessLogic.Merge.Tags
{
    public class StockOptionPlanNameTag : MergeTag
    {
        public StockOptionPlanNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.PlanName;
        }
    }
}
