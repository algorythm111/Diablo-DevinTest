using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class SecurityNameTag : StringTag
    {
        public SecurityNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SecurityTransaction;
         
        protected override string GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value.Security.SecurityName;
        }
    }
}
