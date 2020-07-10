using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class PlanDetailLinkDTO
    {
        public int EntityId { get; set; }
        public int Id { get; set; }
        public string Type { get; set; }
        public LinkedPlanDetailDTO Plan { get; set; }
    }

    public class LinkedPlanDetailDTO
    {
        public string PlanName { get; set; }
        public int Id { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public decimal? SequenceNumber { get; set; }
        public PlanLinkedSecurityDetailDTO Security { get; set; }
    }

    public class PlanLinkedSecurityDetailDTO
    {
        public string SecurityName { get; set; }
    }
}
