using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class ForfeiturePercentageDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string ExperienceGroup { get; set; }
        public decimal? VestingPeriod { get; set; }
        public string AwardType { get; set; } //enum
        public DateTime AsOfDate { get; set; }
        public decimal ForfeitureExperiencePercentage { get; set; }
        public decimal StatisticalForfeitureExperiencePercentage { get; set; }
        public string ForfeitureMethod { get; set; }
    }
}
