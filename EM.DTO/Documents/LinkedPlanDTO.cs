using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedPlanDTO : LinkedRecipientSummaryDTO
    {
        public int PlanId { get; set; }
        public int GrantId { get; set; }
        public string GrantNumber { get; set; }
        public string GrantType { get; set; }
        public DateTime? GrantDate { get; set; }
        public string PlanName { get; set; }
        public decimal? SequenceNumber { get; set; }
        public string GrantStatus { get; set; }
        public string EnvelopeCode { get; set; }
    }
}
