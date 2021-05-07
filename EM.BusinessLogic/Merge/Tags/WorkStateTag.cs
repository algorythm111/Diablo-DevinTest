namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkStateTag : MergeTag
    {
        public WorkStateTag(MergeContext mergeContext)
            : base(mergeContext, "WorkState", "WorkStateOrProv") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.State;
        }
    }
}
