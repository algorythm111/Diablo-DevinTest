using EM.BusinessLogic.Plans.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards.Queries
{
    public class GrantQuery
    {
        public int Id { get; set; }
        public string GrantNumber { get; set; }
        public string GrantType { get; set; }
        public DateTime? GrantDate { get; set; }
        public string GrantPackageCode { get; set; }
        public string PlanName { get; set; }
        public string GrantStatus { get; set; }
        public int PlanId { get; set; }
        public int? GrantPackageCodeId { get; set; }
        public GrantActionSetup GrantActionSetup { get; set; }
    }
}
