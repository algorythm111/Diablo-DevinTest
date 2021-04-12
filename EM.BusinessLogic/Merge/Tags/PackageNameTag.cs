namespace EM.BusinessLogic.Merge.Tags
{
    public class PackageNameTag : MergeTag
    {
        public PackageNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentPackage.Value.Name;
        }
    }
}
