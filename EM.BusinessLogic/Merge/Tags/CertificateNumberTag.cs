namespace EM.BusinessLogic.Merge.Tags
{
    public class CertificateNumberTag : MergeTag
    {
        public CertificateNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value.CertificateNumber?.ToString();
        }
    }
}
