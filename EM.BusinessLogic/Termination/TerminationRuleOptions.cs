using System.Collections.Generic;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRuleOptions : BaseEntity
    {
        public List<LookupValueDomain> Plans { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> TerminationReasons { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> Countries { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> UserCodes { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> GrantCodes { get; set; } = new List<LookupValueDomain>();
    }
}
