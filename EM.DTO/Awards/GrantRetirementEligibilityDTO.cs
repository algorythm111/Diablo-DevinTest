using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
   public class GrantRetirementEligibilityDTO
    {
        public List<GrantEquityHolderRE> GrantEquityHolders { get; set; }
        public int PlanId { get; set; }
        public bool IsAward { get; set; }
    }
    public class GrantEquityHolderRE
    {
        public int grantId { get; set; }
        public DateTime equityHolderRE { get; set; }
    }
}
