using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards.Queries
{
    public class AwardQuery
    {
        public int Id { get; set; }
        public string AwardNumber { get; set; }
        public string AwardType { get; set; }
        public DateTime? AwardDate { get; set; }
        public string GrantPackageCode { get; set; }
        public string PlanName { get; set; }
        public string GrantStatus { get; set; }
        public decimal ShareBalance { get; set; }
        public int PlanId { get; set; }
    }
}
