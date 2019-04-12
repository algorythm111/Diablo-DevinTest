using System;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class FiscalPeriodDTO
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string FiscalPeriodCode { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string FiscalPeriodFrequency { get; set; } // enum

    }
}
