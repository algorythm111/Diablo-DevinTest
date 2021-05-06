namespace EM.BusinessLogic.Merge.Tags
{
    public class WorkPostalCodeTag : MergeTag
    {
        public WorkPostalCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.BusinessAddress.PostalCode;
        }
    }
}
