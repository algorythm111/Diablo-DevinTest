using EM.DTO.Equityholders;
using System;

namespace EM.DTO.ESPP
{
    public class ESPPPurchaseShallowDTO
    {
        public int? EsppPlanId { get; set; }
        public decimal? FmvOnPurchaseDate { get; set; }
        public int Id { get; set; }
        public int? MasterPurchaseId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int? SequenceNumber { get; set; }
        public decimal? TotalCashContribution { get; set; }
    }
}
