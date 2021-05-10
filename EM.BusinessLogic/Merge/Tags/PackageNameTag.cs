using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class PackageNameTag : StringTag
    {
        public PackageNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentPackage.Value.Name;
        }
    }
}
