using EM.DTO.Equityholders;
using System;

namespace EM.DTO.ESPP
{
    public class ESPPPurchaseDTO
    {
        public EquityHolderDTO EquityHolder { get; set; }
        public int Id { get; set; }
        public int PurchasePeriodId { get; set; }
        public int OfferingPeriodId { get; set; }
        public int PlanId { get; set; }
        public int PurchaseId { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public decimal? PurchaseTotal { get; set; }
        //public string TransactionType { get; set; } //enum
        public decimal? TransactionShares { get; set; }
        public decimal? PurchasePrice { get; set; }
        public DateTime? GrantDate { get; set; }
        public decimal? GrantDateFairMarketValue { get; set; }
        public decimal? PurchaseDateFmv { get; set; }
        public decimal? LimitResidual { get; set; }
        public decimal? FractionResidual { get; set; }
        public decimal? TotalContributionsCollected { get; set; }
        public decimal? ValueAsOfGrantDate { get; set; }
        public string Approved { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        public decimal? RefundAmount { get; set; }
        public string Reason { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityholderCode { get; set; }
        public decimal? CarryForwardResidual { get; set; }
        public DateTime? SettlementDate { get; set; }
        public int? MasterPurchaseId { get; set; }
        public string Qualified423Plan { get; set; }
        public string PayrollSiteId { get; set; }
        public string PayrollLocation { get; set; }
        public int EquityholderId { get; set; }
        public decimal? PrevCarryForward { get; set; }
        public decimal? CurrentContribUsed { get; set; }
    }
}
