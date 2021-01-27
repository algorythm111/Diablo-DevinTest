using System;

namespace EM.DTO.Accounting.PerformanceFactors
{
    public class APFPerformanceFactorDTO: BaseDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public string AwardNumber { get; set; }
        public decimal AnalyticsPerformanceFactor { get; set; }
        public int Plan { get; set; }
        public string PlanName { get; set; }
    }
}
