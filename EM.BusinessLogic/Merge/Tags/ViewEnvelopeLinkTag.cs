using EM.BusinessLogic.Merge.Abstractions;

namespace EM.BusinessLogic.Merge.Tags
{
    public class ViewEnvelopeLinkTag : StringTag
    {
        public ViewEnvelopeLinkTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.DocumentManagement;

        protected override string GetValue(params string[] parameters)
        {
            var value = Context.DocumentEnvelope.Value.VendorAccessURL.AbsoluteUri;
            return value;
        }
    }
}
