using System;
using System.Collections.Generic;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination.Validation;
using FluentValidation;

namespace EM.BusinessLogic.Termination
{
    public class TerminationRule : BaseEntity
    {
        public List<AwardType> AwardTypes { get; set; }

        public List<LookupValueDomain> Plans { get; set; }

        public LookupValueDomain TerminationReason { get; set; }
        
        public TerminationRuleAction Action { get; set; }

        public List<Qualification> Qualifications { get; set; } = new List<Qualification>();

        [Obsolete("This property is obsolete. Use the Action.ProrationSettings property instead.")]
        public ProrationSettings ProrationSettings { get; set; }

        public void Validate()
        {
            new TerminationRuleValidator().ValidateAndThrow(this);
        }
    }
}
