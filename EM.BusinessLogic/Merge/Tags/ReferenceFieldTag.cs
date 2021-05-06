namespace EM.BusinessLogic.Merge.Tags
{
    public class ReferenceFieldTag : MergeTag
    {
        public ReferenceFieldTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ReferenceField;
        }
    }
}
