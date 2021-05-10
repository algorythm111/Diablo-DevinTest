using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class EnvelopeCodeTag : StringTag
    {
        public EnvelopeCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentEnvelope.Value.EnvelopeCode;
        }
    }
}
