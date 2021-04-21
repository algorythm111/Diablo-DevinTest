using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RecipientRoleTag : MergeTag
    {
        public RecipientRoleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var value = Context.EnvelopeRecipients.Value
                .FirstOrDefault(x => x.Id == Context.EnvelopeRecipientId)?.RecipientRole.ToString();

            return value;
        }
    }
}
