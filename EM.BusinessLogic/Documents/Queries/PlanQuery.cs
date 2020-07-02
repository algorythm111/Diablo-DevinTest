using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class PlanQuery
    {
        public int LinkId { get; set; }
        public string PlanName { get; set; }
        public int Id { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string SecurityName { get; set; }
        public decimal? SequenceNumber { get; set; }
    }
}
