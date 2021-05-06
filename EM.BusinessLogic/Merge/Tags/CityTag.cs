using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CityTag : MergeTag
    {
        public CityTag(MergeContext mergeContext)
            : base(mergeContext, "City", "ResCity") { }

        public override TagClass TagClass => TagClass.EquityHolder;
         
        protected override string GetValue(params string[] parameters)
        {
            return Context.EquityHolder.Value.ResidentialAddress.City;
        }
    }
}
