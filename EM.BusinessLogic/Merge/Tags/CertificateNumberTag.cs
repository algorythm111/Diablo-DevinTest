namespace EM.BusinessLogic.Merge.Tags
{
    public class CertificateNumberTag : MergeTag
    {
        public CertificateNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.SecurityTransaction;

        protected override string GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value.CertificateNumber?.ToString();
        }
    }
}
