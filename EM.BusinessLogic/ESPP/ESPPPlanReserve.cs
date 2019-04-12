using System;


namespace EM.BusinessLogic.ESPP
{
    public class ESPPPlanReserve
    {
        public int PlanId { get; set; }
        public DateTime ReserveDate { get; set; }
        public int? ReserveShares { get; set; }
       // public DateTime? LastModDateTime { get; set; }
       // public int? LastModUserId { get; set; }
    }
}
