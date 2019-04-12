using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPEquityholderPayrollDataRaw
    {
        public decimal? ANNUALSALARY { get; set; }
        public DateTime ASOFDATE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public string PAYPERIODFREQUENCY { get; set; }
        public decimal? PAYROLLDATAID { get; set; }

    }
}
