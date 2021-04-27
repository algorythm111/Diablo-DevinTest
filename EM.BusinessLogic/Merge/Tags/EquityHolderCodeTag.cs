using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class EquityHolderCodeTag : StringTag
    {
        public EquityHolderCodeTag(MergeContext mergeContext)
            : base(mergeContext, "ParticipantId", "EquityHolderCode") { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.EquityHolderCode;
        }
    }
}
