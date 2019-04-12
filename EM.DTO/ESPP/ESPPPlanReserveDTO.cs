using System;
using EM.DTO.Securities;

namespace EM.DTO.ESPP
{
    public class ESPPPlanReserveDTO
    {
        public int PlanId { get; set; }
        public DateTime ReserveDate { get; set; }
        public int ReserveShares { get; set; }
       // public DateTime LastModDateTime { get; set; }
       // public int LastModUserId { get; set; }
    }
}
