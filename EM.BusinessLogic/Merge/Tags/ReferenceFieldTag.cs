namespace EM.BusinessLogic.Merge.Tags
{
    public class ReferenceFieldTag : MergeTag
    {
        public ReferenceFieldTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.EquityHolder;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ReferenceField;
        }
    }
}
