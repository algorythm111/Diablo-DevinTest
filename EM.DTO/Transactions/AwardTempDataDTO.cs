using System.Collections.Generic;

namespace EM.DTO.Transactions
{
    public class AwardTempDataDTO
    {
        public AwardTempDataDTO()
        {
            AwardTempTaxableEvents = new List<AwardTempTaxableEventDTO>();
            AwardTempSecurityIssues = new List<AwardTempSecurityIssueDTO>();
            AwardTempRsuDeferrals = new List<AwardTempRsuDeferralDTO>();
        }

        public List<AwardTempTaxableEventDTO> AwardTempTaxableEvents { get; set; }
        public List<AwardTempSecurityIssueDTO> AwardTempSecurityIssues { get; set; }
        public List<AwardTempRsuDeferralDTO> AwardTempRsuDeferrals { get; set; }
    }
}