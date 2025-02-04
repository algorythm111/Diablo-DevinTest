using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.DTO.Accounting.PerformanceFactors
{
    public class PerformanceFlagsDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AwardType { get; set; } // enum
        public string AwardNumber { get; set; } 
        public decimal PlanId { get; set; }
        public string PlanName { get; set; }
        public DateTime? GrantDate { get; set; }
        public string Flag { get; set; } //enum
        public DateTime AsOfDate { get; set; }
        public int? METRIC { get; set; }
        public DateTime? CYCLEDATE { get; set; }
        public List<EquityHolderAttributeDTO> ParticipantAttributes { get; set; }
    }
}
