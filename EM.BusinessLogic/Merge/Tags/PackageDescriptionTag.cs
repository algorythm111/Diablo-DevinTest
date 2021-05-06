namespace EM.BusinessLogic.Merge.Tags
{
    public class PackageDescriptionTag : MergeTag
    {
        public PackageDescriptionTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.DocumentPackage;

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentPackage.Value.Description;
        }
    }
}
