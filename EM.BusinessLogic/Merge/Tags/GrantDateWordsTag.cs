using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Humanizer;

namespace EM.BusinessLogic.Merge.Tags
{
    public class GrantDateWordsTag : MergeTag
    {
        public GrantDateWordsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            var date = Context.Award.Value?.GrantDate;
            if (date.HasValue)
            {
                var value = date.Value.ToOrdinalWords();
                return value;
            }

            return null;
        }
    }
}
