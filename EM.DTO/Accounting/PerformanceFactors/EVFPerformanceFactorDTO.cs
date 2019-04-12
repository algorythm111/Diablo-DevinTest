using System;

namespace EM.DTO.Accounting.PerformanceFactors
{
    public class EVFPerformanceFactorDTO : BaseDto
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime AsOfDate { get; set; }
        public string AwardNumber { get; set; }
        public decimal ExpectedVestFactor { get; set; }
        public int Plan { get; set; }
        public int GrantPackageCodeId { get; set; }
        public string GrantPackageCode { get; set; }
        public string PlanName { get; set; }
    }
}
