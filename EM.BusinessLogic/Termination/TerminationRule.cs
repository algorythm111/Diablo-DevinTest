using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRule : BaseEntity
    {
        public string TerminationRuleName { get; set; }

        public List<AwardType> AwardTypes { get; set; }

        public List<LookupValueDomain> Plans { get; set; }

        public List<LookupValueDomain> TerminationReasons { get; set; }

        public void Validate()
        {
            new TerminationRuleValidator().ValidateAndThrow(this);
        }
    }
}
