using System.Collections.Generic;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRuleOptions : BaseEntity
    {
        public List<LookupValueDomain> Plans { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> TerminationReasons { get; set; } = new List<LookupValueDomain>();
        public List<LookupValueDomain> Countries { get; set; } = new List<LookupValueDomain>();
        public List<EquityHolderAttributeResult> EquityHolderAttributes { get; set; } = new List<EquityHolderAttributeResult>();
        public List<GrantAttributeResult> GrantAttributes { get; set; } = new List<GrantAttributeResult>();
        public List<CriteriaMetadata> CriteriaMetadata { get; set; } = new List<CriteriaMetadata>();
    }
}
