using EM.BusinessLogic.Interfaces;
using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPPurchaseShallow : BaseEntity
    {
        public int? EsppPlanId { get; set; }
        public decimal? FmvOnPurchaseDate { get; set; }
        public int? MasterPurchaseId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PurchasePrice { get; set; }
        public int? SequenceNumber { get; set; }
        public decimal? TotalCashContribution { get; set; }
    }
}
