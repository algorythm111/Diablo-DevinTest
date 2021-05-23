using System;
using System.Collections.Generic;

namespace EM.DTO.Securities
{
    public class SeedCapitalDto
    {
        public SeedCapitalDto()
        {
            CurrentAuthorizedShares = null;
            InterestRates = new List<InterestRateDto>();
            InterestRateSchedules = new List<InterestRateScheduleDto>();
        }

        public string AccrualDays { get; set; }
        public decimal? AdditionalConversionCost { get; set; }
        public DateTime? BoardApprovalDate { get; set; }
        public int CompanyId { get; set; }
        public decimal ConversionPrice { get; set; }
        public int? ConversionSecurityId { get; set; }
        public bool ConvertAccruedInterest { get; set; }
        /// <remarks>
        /// Used for compatibility so that <see cref="SeedCapitalDto"/> types and
        /// <see cref="SecurityDTO"/> types can be displayed on the same list page in the
        /// Settings, Securities view. Property name should match
        /// <see cref="SecurityDTO.CurrentAuthorizedShares"/>.
        /// </remarks>
        public decimal? CurrentAuthorizedShares { get; }

        /// <remarks>
        /// Used for compatibility so that <see cref="SeedCapitalDto"/> types and
        /// <see cref="SecurityDTO"/> types can be displayed on the same list page in the
        /// Settings, Securities view. Property name should match
        /// <see cref="SecurityDTO.DateCreated"/>.
        /// </remarks>
        public DateTime? DateCreated
        {
            get { return BoardApprovalDate; }
        }
        public DateTime? DebtMaturityDate { get; set; }
        public decimal? DiscountPercentage { get; set; }

        /// <remarks>
        /// Used for compatibility so that <see cref="SeedCapitalDto"/> types and
        /// <see cref="SecurityDTO"/> types can be displayed on the same list page in the
        /// Settings, Securities view. Property name should match
        /// <see cref="SecurityDTO.DisplaySecurityName"/>.
        /// </remarks>
        public string DisplaySecurityName
        {
            get { return SecurityName; }
        }
        public string FractionalSharePayoutMethod { get; set; }
        public int Id { get; set; }
        public string InterestCalculationFrequency { get; set; }
        public bool InterestCompounding { get; set; }
        public string InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
        public List<InterestRateDto> InterestRates { get; }
        public List<InterestRateScheduleDto> InterestRateSchedules { get; }
        public bool InterestRateVariesOverTime { get; set; }
        public decimal MaxAuthorizedPrincipal { get; set; }
        public decimal? PostMoneyValuation { get; set; }
        public decimal? PreMoneyValuation { get; set; }
        public string SecurityName { get; set; }
        public string SecurityType { get; set; }
        public int SecurityTypeId { get; set; }
        public int SeedCapitalStartingNumber { get; set; }
        public int SequenceNumber { get; set; }
        public bool SingleInterestRate { get; set; }
        public decimal ModelingConversionPrice { get; set; }

        /// <remarks>
        /// Used for compatibility so that <see cref="SeedCapitalDto"/> types and
        /// <see cref="SecurityDTO"/> types can be displayed on the same list page in the
        /// Settings, Securities view. Property name should match
        /// <see cref="SecurityDTO.TickerSymbol"/>.
        /// </remarks>
        public string TickerSymbol
        {
            get { return null; }
        }

        /// <remarks>
        /// Used for compatibility so that <see cref="SeedCapitalDto"/> types and
        /// <see cref="SecurityDTO"/> types can be displayed on the same list page in the
        /// Settings, Securities view. Property name should match
        /// <see cref="SecurityDTO.TotalOutstandingShares"/>.
        /// </remarks>
        public decimal? TotalOutstandingShares
        {
            get { return null; }
        }
        public decimal? ValuationCap { get; set; }

        public bool IsProposed { get; set; }
    }
}