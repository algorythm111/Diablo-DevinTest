
namespace EM.BusinessLogic.Merge.Tags
{
    public class NumberOfSharesTag : MergeTag
    {
        public NumberOfSharesTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.SecurityTransaction.Value?.SharesIssued.ToString();
        }
    }
}
