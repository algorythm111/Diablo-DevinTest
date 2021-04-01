using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class UserCodeTag : MergeTag
    {

        /* should match:
                UserCode1
                UserCode2
                UserCode3
                UserCode4
                UserCode5
                UserCode6
                UserCode7
                UserCode8
                UserCode9
                UserCode10
                UserCode11
                UserCode12
        */

        public UserCodeTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            // this.mergeContext.EquityHolder.Value
            throw new NotImplementedException();
        }

        public override bool Indexed => true;
    }
}
