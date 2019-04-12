using EM.DTO.Equityholders;
using System;

namespace EM.DTO.ESPP
{
    public class ESPPEquityholderPayrollDataShallowDTO
    {
        public decimal? AnnualSalary { get; set; }
        public DateTime AsOfDate { get; set; }
        public int EquityholderId { get; set; }
        public int Id { get; set; }
        public string PayPeriodFrequency { get; set; }//enum
    }
}
