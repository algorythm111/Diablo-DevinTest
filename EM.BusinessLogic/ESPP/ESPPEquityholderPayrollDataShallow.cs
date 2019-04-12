using EM.BusinessLogic.ESPP.Enums;
using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEquityholderPayrollDataShallow : BaseEntity
    {
        public decimal? AnnualSalary { get; set; }
        public DateTime AsOfDate { get; set; }
        public int EquityholderId { get; set; }
        public ESPPEquityholderPayPeriod PayPeriodFrequency { get; set; }
    }
}
