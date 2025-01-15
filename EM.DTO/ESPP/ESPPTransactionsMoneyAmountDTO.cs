using System;

namespace EM.DTO.ESPP
{
    public class ESPPTransactionsMoneyAmountDTO
    {
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public decimal? EquityHolderId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public String EquityHolderName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public String EquityHolderCode { get; set; }
        public decimal PlanId { get; set; }
        public String PlanName { get; set; }
        public decimal OfferingPeriodid { get; set; }
        public String OfferingPeriodNumber { get; set; }
        public DateTime? OfferingPeriodBeginDate { get; set; }
        public DateTime? OfferingPeriodEndDate { get; set; }
        public decimal? OfferingPeriodBeginFmv { get; set; }
        public decimal PurchasePeriodid { get; set; }
        public decimal? PurchasePeriodNumber { get; set; }
        public DateTime? PurchasePeriodBeginDate { get; set; }
        public DateTime? PurchasePeriodEndDate { get; set; }
        public decimal? PurchasePeriodBeginFmv { get; set; }
        public decimal Amount { get; set; }
        public DateTime EventDate { get; set; }
        public decimal? Shares { get; set; }
        public String EventTypeCode { get; set; }
        public decimal? PurchaseDateFmv { get; set; }
        public decimal? PurchasePrice { get; set; }
        public String EventTypeDesc { get; set; }
        public string PayrollSiteId { get; set; }
        public string PlanSecurityCurrency { get; set; }
    }
}
