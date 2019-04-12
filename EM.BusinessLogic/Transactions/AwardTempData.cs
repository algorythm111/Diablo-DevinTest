using System.Collections.Generic;

namespace EM.BusinessLogic.Transactions
{
    public class AwardTempData
    {
        public AwardTempData()
        {
            AwardTempTaxableEvents = new List<AwardTempTaxableEvent>();
            AwardTempSecurityIssues = new List<AwardTempSecurityIssue>();
            AwardTempRsuDeferrals = new List<AwardTempRsuDeferral>();
        }

        public List<AwardTempTaxableEvent> AwardTempTaxableEvents { get; set; }
        public List<AwardTempSecurityIssue> AwardTempSecurityIssues { get; set; }
        public List<AwardTempRsuDeferral> AwardTempRsuDeferrals { get; set; }
    }
}