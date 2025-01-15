using System;
using EM.DTO.Equityholders;

namespace EM.DTO.ESPP
{
    public class ESPPContributionDTO
    {
        public int Id { get; set; }
        public EquityHolderDTO EquityHolder { get; set; }
        public DateTime ContributionDate { get; set; }
        public int PurchasePeriodId { get; set; }
        public string EsppContributionType { get; set; } //enum
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } //enum
        [MaskAttribute(PropertyName = MaskableProperty.DisplayName)]
        public string DisplayName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        public string PayrollSiteId { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public decimal ContributionAmountInput { get; set; }
        public decimal CurrencyExchangeRate { get; set; }
        public string ContributionCurrency { get; set; }
    }
}
