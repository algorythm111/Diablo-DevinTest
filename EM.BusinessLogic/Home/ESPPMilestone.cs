using System;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Home.Enums;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Home
{
    public class ESPPMilestone : BaseEntity
    {
        public string Category { get; set; }
        public string Name { get; set; }
        public int OfferingPeriodId { get; set; }
        public int? PPEPId { get; set; }
        public DateTime? MilestoneDate { get; set; }
    }
}
