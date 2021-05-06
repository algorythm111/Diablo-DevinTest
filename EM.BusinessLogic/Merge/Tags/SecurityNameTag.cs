namespace EM.BusinessLogic.Merge.Tags
{
    public class SecurityNameTag : MergeTag
    {
        public SecurityNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.SecurityTransaction;
         
        protected override string GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value.Security.SecurityName;
        }
    }
}
