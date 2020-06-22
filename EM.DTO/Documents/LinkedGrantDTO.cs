using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedGrantDTO : LinkedRecipientSummaryDTO
    {
        public string GrantNumber { get; set; }
        public string AwardType { get; set; }
        public DateTime GrantDate { get; set; }
        public string GrantStatus { get; set; }
        public string PlanName { get; set; }
        public string GrantPackageCode { get; set; }
    }
}
