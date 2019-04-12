using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityHolderDataRaw
    {
        public decimal ANNUALSALARY { get; set; }
        public DateTime ASOFDATE { get; set; }
        public decimal EQUITYHOLDERID { get; set; }
        public string RELATIONSHIPTOCOMPANYCODE { get; set; }
        public string STATUSCODE { get; set; }
    }
}
