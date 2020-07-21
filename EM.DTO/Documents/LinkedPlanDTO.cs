using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Documents
{
    public class LinkedPlanDTO : LinkedAwardDTO
    {
        public int PlanId { get; set; }
        public decimal? SequenceNumber { get; set; }
    }
}
