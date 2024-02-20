using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class DividendRateDTO
    {
        public int SecurityId { get; set; }
        public DateTime AsOfDate { get; set; }
        public decimal Rate { get; set; }
        public string SecurityName { get; set; }
        public string AccountingStandard { get; set; }
    }
}
