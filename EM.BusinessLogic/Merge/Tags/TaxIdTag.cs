namespace EM.BusinessLogic.Merge.Tags
{
    public class TaxIdTag : MergeTag
    {
        public TaxIdTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.TaxID;
        }
    }
}
