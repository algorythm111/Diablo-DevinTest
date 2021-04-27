
namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesTag : StringTag
    {
        public NumberOfSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public decimal GetSharesIssued()
        {
            return Context.SecurityTransaction.Value.SharesIssued;
        }

        protected override string GetValue(params string[] parameters)
        {
            var shares = GetSharesIssued();
            return FormatNumber(shares);
        }
    }
}
