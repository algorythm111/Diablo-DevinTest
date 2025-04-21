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

        public string TerminationAction { get; set; }

        public List<Qualification> Qualifications { get; set; } = new List<Qualification>();

        public ProrationSettings ProrationSettings { get; set; }

        public int? GracePeriod { get; set; }

        public CommonDateType? GracePeriodUnit { get; set; }

        public void Validate()
        {
            new TerminationRuleValidator().ValidateAndThrow(this);
        }
    }
}
