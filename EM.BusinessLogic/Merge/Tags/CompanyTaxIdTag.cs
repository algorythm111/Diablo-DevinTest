namespace EM.BusinessLogic.Merge.Tags
{
    public class CompanyTaxIdTag : MergeTag
    {
        public CompanyTaxIdTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Company;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.TaxId;
        }
    }
}
