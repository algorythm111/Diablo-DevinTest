using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderQualifier
    {
        public DateTime AsOfDate { get; set; }
        public bool CaseInsensitive { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string TaxIdLastFour { get; set; }
        public string ResidentialPostalCodeFirstFive { get; set; }
    }
}
