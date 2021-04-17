namespace EM.BusinessLogic.Merge.Tags
{
    public class PackageDescriptionTag : MergeTag
    {
        public PackageDescriptionTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.DocumentPackage.Value.Description;
        }
    }
}
