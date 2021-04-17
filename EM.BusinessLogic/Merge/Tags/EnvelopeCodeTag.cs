namespace EM.BusinessLogic.Merge.Tags
{
    public class EnvelopeCodeTag : MergeTag
    {
        public EnvelopeCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            return Context.DocumentEnvelope.Value.EnvelopeCode;
        }
    }
}
