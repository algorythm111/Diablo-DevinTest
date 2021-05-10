namespace EM.BusinessLogic.Merge.Tags
{
    public class EnvelopeCodeTag : MergeTag
    {
        public EnvelopeCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.DocumentManagement;

        protected override string GetValue(params string[] parameters)
        {
            return Context.DocumentEnvelope.Value.EnvelopeCode;
        }
    }
}
