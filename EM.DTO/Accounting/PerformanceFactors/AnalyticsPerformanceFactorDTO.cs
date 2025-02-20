using EM.DTO.Companies;
using System;
using System.Collections.Generic;

namespace EM.DTO.Accounting.PerformanceFactors
{
    public class AnalyticsPerformanceFactorDTO: BaseDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public string AwardNumber { get; set; }
        public decimal AnalyticsPerfFactor { get; set; }
        public int Plan { get; set; }
        public string PlanName { get; set; }
        public DateTime? VestingDate { get; set; }
        public decimal? MetricNumber { get; set; }
        public List<EquityHolderAttributeDTO> ParticipantAttributes { get; set; }
    }
}
