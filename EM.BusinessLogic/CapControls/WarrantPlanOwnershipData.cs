using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class WarrantPlanOwnershipData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalInvestorKey { get; set; }
        public string ExternalSecuritySeriesKey { get; set; }
        public int SharesIssued { get; set; }
        public DateTime? IssuedDate { get; set; }
        public  string OwnershipId { get; set; }
        public decimal GrantPrice { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public DateTime? CancelDate { get; set; }
        public DateTime? VestingStartDate { get; set; }
        public int? ExpireDaysAfterTermination { get; set; }
        public string Status { get; set; }
    }
}
