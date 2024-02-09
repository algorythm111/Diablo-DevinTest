using System;
using System.Collections.Generic;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class PricingTermExpectedLifeDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string ExperienceGroup { get; set; }
        public decimal? VestingYears { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal? ExpectedLife { get; set; }
        public decimal? DaysAfterVest { get; set; }
        public string AccountingStandard { get; set; }
    }
}
