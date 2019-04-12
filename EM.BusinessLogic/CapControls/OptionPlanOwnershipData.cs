using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class OptionPlanOwnershipData
    {
        public string InvestorName { get; set; }
        public string ExternalOwnershipKey { get; set; }
        public string ExternalSecuritySeriesKey { get; set; }
        public int ExternalInvestorKey { get; set; }
        public string GrantType { get; set; }
        public int SharesGranted { get; set; }
        public decimal GrantPrice { get; set; }
        public DateTime GrantDate { get; set; }
        public DateTime? VestingStartDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string GrantNumber { get; set; }
        public DateTime? CancellationDate { get; set; }
        public int? NbrDaysGrantExpires { get; set; }
        public int VestingScheduleId { get; set; }
        public string Status { get; set; }
        public int TotalVested { get; set; }
        public int BaseSharesGranted { get; set; }
    }
}
