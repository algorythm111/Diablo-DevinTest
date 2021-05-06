namespace EM.BusinessLogic.Merge.Tags
{
    public class StockOptionPlanNameTag : MergeTag
    {
        public StockOptionPlanNameTag(MergeContext mergeContext)
            : base(mergeContext, "StockOptionPlanName", "PlanName") { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            return Context.Award.Value.PlanName;
        }
    }
}
