using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class GrantDetailLinkDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public string EnvelopeStatus { get; set; }
        public LinkedGrantDetailDTO Grant { get; set; }
    }
    public class LinkedGrantDetailDTO
    {
        public int Id { get; set; }
        public string AwardNumber { get; set; }
        public string AwardType { get; set; }
        public DateTime? GrantDate { get; set; }
        public string GrantStatus { get; set; }
        public string PlanName { get; set; }
        public LinkedEquityHolderDetailDTO EquityHolder { get; set; }

    }
}
