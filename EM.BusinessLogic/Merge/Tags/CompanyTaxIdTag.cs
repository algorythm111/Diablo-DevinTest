namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyTaxIdTag : MergeTag
    {
        public CompanyTaxIdTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.Company.Value.TaxId;
        }
    }
}
