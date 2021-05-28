using EM.BusinessLogic.Merge.Abstractions;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantCodeTag : StringTag
    {
        public GrantCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;

        public override IEnumerable<int> IndexRange => Enumerable.Range(1, 10);

        protected override string GetValue(params string[] parameters)
        {
            if (parameters?.Length > 0)
            {
                var award = Context.Award.Value;
                var grantCode = award.GrantCodes.FirstOrDefault(x => x.ObjectKey == $"GRANTCODE{parameters[0]}");
                if (grantCode != null)
                {
                    switch (grantCode.ControlType)
                    {
                        case "text": return grantCode.ValueFromCode;
                        case "checkbox": return grantCode.CheckboxValueFromCode ? "YES" : "NO";
                    }
                }
            }

            return null;
        }
    }
}
