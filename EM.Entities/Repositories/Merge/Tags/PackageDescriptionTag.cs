namespace EM.Entities.Repositories.Merge.Tags
{
    public class PackageDescriptionTag : MergeTag
    {
        public PackageDescriptionTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return Context.Package.Value.Description;
        }
    }
}
