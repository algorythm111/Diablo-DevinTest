using EM.BusinessLogic.Merge.Abstractions;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class PartnerTag : StringTag
    {
        public PartnerTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Partner;

        protected override string GetValue(params string[] parameters)
        {
            if (parameters != null && parameters.Any())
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
