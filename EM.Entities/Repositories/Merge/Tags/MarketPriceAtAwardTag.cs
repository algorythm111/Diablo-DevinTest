using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class MarketPriceAtAwardTag : MergeTag
    {
        public MarketPriceAtAwardTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            return this.Context.RestrictedAward.Value.MarketPriceAtAward.ToString(); // TODO format?
        }
    }
}
