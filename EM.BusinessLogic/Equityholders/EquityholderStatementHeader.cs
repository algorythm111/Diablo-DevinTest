using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityholderStatementHeader
    {
        public string Name { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public string Department { get; set; }
        public string EquityholderCode { get; set; }
        public DateTime? TermDate { get; set; }
    }
}
