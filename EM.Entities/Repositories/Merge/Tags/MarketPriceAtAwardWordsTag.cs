using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class MarketPriceAtAwardWordsTag : MergeTag
    {
        private readonly MarketPriceAtAwardTag marketPriceAtAwardTag;

        public MarketPriceAtAwardWordsTag(MergeContext mergeContext)
            : base(mergeContext)
        {
            marketPriceAtAwardTag = new MarketPriceAtAwardTag(mergeContext);
        }

        public override string GetValue(params string[] parameters)
        {
            var decimalValue = decimal.Parse(marketPriceAtAwardTag.GetValue());
            // return decimalValue.ToWords(); // TODO install Humanizer lib from nuget

            throw new NotImplementedException();
        }
    }
}
