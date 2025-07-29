using System;

namespace EM.DTO.Transactions
{
    public class InterimAwardDTO
    {
        public int Id { get; set; }
        public string AwardNumber { get; set; }
        public int EquityholderId { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.ParticipantId)]
        public string EquityholderCode { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.FirstName)]
        public string Name { get; set; }
        public string EventType { get; set; }
        public DateTime? EventDate { get; set; }
        public string AwardType { get; set; }
        public string RestrictedStockTypeCode { get; set; }
        public DateTime? AwardDate { get; set; }
        public decimal? SharesGranted { get; set; }
        public DateTime? VestDate { get; set; }
        public DateTime? SuspensionReleaseDate { get; set; }
        public DateTime? GrantAcceptanceReleaseDate { get; set; }
        public DateTime? DeferredDate { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? RetirementEligibilityDate { get; set; }
        public DateTime? TaxationRetirementEligibilityDate { get; set; }
        public string StockOptionPlanName { get; set; }
        [MaskAttribute(PropertyName = MaskableProperty.Relationship)]
        public string Relationship { get; set; }
        public string EquityholderStatus { get; set; }
        public string Country { get; set; }
        public string Subsidiary { get; set; }
        public string Branch { get; set; }
        public string Labels { get; set; }
        public string GrantPackageCode { get; set; }
        public decimal? NumberOfEventShares { get; set; }
        public decimal? DeuSharesAwarded { get; set; }
        public DateTime? MarketPriceDate { get; set; }
        public DateTime? AsOfDate { get; set; }
        public decimal? MarketPrice { get; set; }
        public int? DivEquivalentsId { get; set; }
        public decimal? FMV { get; set; }

    }
}