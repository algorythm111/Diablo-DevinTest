namespace EM.BusinessLogic.Merge.Tags
{
    public class PackageNameTag : MergeTag
    {
        public PackageNameTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.DocumentPackage;

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentPackage.Value.Name;
        }
    }
}
