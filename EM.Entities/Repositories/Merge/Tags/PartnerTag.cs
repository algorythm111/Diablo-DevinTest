using System.Linq;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class PartnerTag : MergeTag
    {
        public PartnerTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            if (parameters.Any())
            {
                var key = parameters[0];

                if (Context.PartnerDictionary.Value.TryGetValue(key, out string value))
                {
                    return value;
                }
            }

            return null;
        }
    }
}
