using EM.Entities.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories.Merge.Tags
{
    public class PrincipalIssuedTag : MergeTag
    {
        public PrincipalIssuedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override string GetValue(params string[] parameters)
        {
            var value = Context.SeedCapitalIssuance.Value.PrincipalIssued.ToString();
            return value;
        }
    }
}
