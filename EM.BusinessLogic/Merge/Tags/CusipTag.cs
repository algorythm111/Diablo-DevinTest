namespace EM.BusinessLogic.Merge.Tags
{
    public class CusipTag : MergeTag
    {
        public CusipTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Company;
        
        protected override string GetValue(params string[] parameters)
        {
            return Context.Company.Value.CUSIP;
        }
    }
}
