namespace EM.Entities.Repositories.Merge.Tags
{
    public class PackageNameTag : MergeTag
    {
        public PackageNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.Package.Value.Name;
        }
    }
}
