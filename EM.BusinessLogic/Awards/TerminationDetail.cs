using System;
using EM.BusinessLogic.Lookup;
using EM.BusinessLogic.Termination;

namespace EM.BusinessLogic.Awards
{
    public class TerminationDetail
    {
        public DateTime TerminationDate { get; set; }
        public ComplexTerminationAction TerminationAction { get; set; }
        public LookupValueDomain TerminationReason { get; set; }
        public LookupValueDomain FlipTerminationReason { get; set; }
        public decimal? GracePeriod { get; set; }
        public string GracePeriodUnit { get; set; }
        public decimal? Expiration { get; set; }
        public string ExpirationUnit { get; set; }
    }
}
