using System;
using System.Collections.Generic;

namespace EM.DTO.Awards
{
   public class GrantRetirementEligibilityDTO
    {
        public List<int> GrantIds { get; set; }
        public int PlanId { get; set; }
        public bool IsAward { get; set; }
    }
}
