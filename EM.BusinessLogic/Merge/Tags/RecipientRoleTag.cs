using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class RecipientRoleTag : StringTag
    {
        public RecipientRoleTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.DocumentManagement;

        protected override string GetValue(params string[] parameters)
        {
            var value = Context.EnvelopeRecipients.Value
                .Single(x => x.Id == Context.EnvelopeRecipientId).RecipientRole.ToString();

            return value;
        }
    }
}
