using System;

namespace EM.DTO.Home
{
    public class ESPPMilestoneDTO
    {
        public string Category { get; set; }
        public string Name { get; set; }
        public int OfferingPeriodId { get; set; }
        public int? PPEPId { get; set; }
        public DateTime? MilestoneDate { get; set; }
    }
}
