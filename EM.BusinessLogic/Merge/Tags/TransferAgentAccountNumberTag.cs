using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class TransferAgentAccountNumberTag : StringTag
    {
        public TransferAgentAccountNumberTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.TransferAgentAccountNumber;
        }
    }
}
