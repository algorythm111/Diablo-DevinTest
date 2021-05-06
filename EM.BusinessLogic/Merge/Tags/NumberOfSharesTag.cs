
namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesTag : MergeTag
    {
        public NumberOfSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal GetSharesIssued()
        {
            return Context.SecurityTransaction.Value.SharesIssued;
        }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            var shares = GetSharesIssued();
            return FormatNumber(shares);
        }
    }
}
