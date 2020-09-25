using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedGrantEnvelopeDTO : LinkedRecipientEnvelopeDTO
    {
        public DateTime? GrantDate { get; set; }
        public string GrantNumber { get; set; }
        public string GrantPackageCode { get; set; }
        public string GrantStatus { get; set; }
        public string GrantType { get; set; }
        public string PlanName { get; set; }
        public int? PlanId { get; set; }
        public string EventType { get; set; }
        public string EventStatus { get; set; }
        public DateTime? EventDate { get; set; }
        public decimal? EventShares { get; set; }
        public int? EventSequenceNumber { get; set; }
    }
}
