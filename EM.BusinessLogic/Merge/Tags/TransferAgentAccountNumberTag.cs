namespace EM.BusinessLogic.Merge.Tags
{
    public class TransferAgentAccountNumberTag : MergeTag
    {
        public TransferAgentAccountNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.TransferAgentAccountNumber;
        }
    }
}
