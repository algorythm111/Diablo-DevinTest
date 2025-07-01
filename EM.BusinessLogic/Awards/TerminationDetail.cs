using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Interfaces.Validation;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Termination;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class TerminationDetail
    {
        public DateTime TerminationDate { get; set; }
        public ComplexTerminationAction TerminationAction { get; set; }
        public LookupValueDomain TerminationReason { get; set; }
        public decimal? GracePeriod { get; set; }
        public string GracePeriodUnit { get; set; }
        public decimal? Expiration { get; set; }
        public string ExpirationUnit { get; set; }
        public LookupValueDomain FlipTerminationType { get; set; }
    }
}
