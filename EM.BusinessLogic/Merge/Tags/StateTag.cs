namespace EM.BusinessLogic.Merge.Tags
{
    public class StateTag : MergeTag
    {
        public StateTag(MergeContext mergeContext)
            : base(mergeContext, "State", "ResState", "ResStateOrProv") { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.State;
        }
    }
}
