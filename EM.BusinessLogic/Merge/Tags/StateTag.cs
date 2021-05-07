namespace EM.BusinessLogic.Merge.Tags
{
    public class StateTag : MergeTag
    {
        public StateTag(MergeContext mergeContext)
            : base(mergeContext, "State", "ResState", "ResStateOrProv") { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.State;
        }
    }
}
