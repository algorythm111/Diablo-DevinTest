using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RecipientRoleTag : MergeTag
    {
        public RecipientRoleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override object GetValue(params string[] parameters)
        {
            var value = Context.DocumentPackage.Value.Recipients
                .FirstOrDefault(x => x.Id == Context.DocumentEnvelopeRecipientId)?.Role;

            return value;
        }
    }
}
