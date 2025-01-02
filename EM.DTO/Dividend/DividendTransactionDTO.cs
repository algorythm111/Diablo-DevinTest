using System;

namespace EM.DTO.Dividend
{
    public class DividendTransactionDTO
    {
        public int Id { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string Name { get; set; }
        public string StockOptionPlanName { get; set; }
        public decimal? StockOptionPlanId { get; set; }
        public string RSTypeCode { get; set; }
        public string RestrictedStockTypeCode { get; set; }
        public decimal? AwardId { get; set; }
        public string GrantType { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public decimal? EquityHolderId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityHolderCode { get; set; }
        public DateTime? AwardDate { get; set; }
        public DateTime? PaymentDate { get; set; }
        public decimal? CalcPrice { get; set; }
        public decimal? CalcPriceFormatted { get; set; }
        public decimal? SharesHeld { get; set; }
        public decimal? UnvestedUnits { get; set; }
        public decimal? VestedUnits { get; set; }
        public decimal? TotalPayment { get; set; }
        public decimal? SharesPaid { get; set; }
        public string Location { get; set; }
        public decimal? SequenceNumber { get; set; }
        public string AwardNumber { get; set; }
        public bool IsProcessed { get; set; }
        public decimal? CancelledShares { get; set; }
        public string SecurityCurrency { get; set; }
        public decimal? CurrentResidualAmount { get; set; }
        public decimal? PreviousResidualAmount { get; set; }
        public decimal? ResidualShare { get; set; }
        public decimal? ResidualAdjustedDIVEQSID { get; set; }
        public string ResidualAdjustedDIVEQSIDSREF { get; set; }
        public bool? HideCheckbox { get; set; }
    }
}
