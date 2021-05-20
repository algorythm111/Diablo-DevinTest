using System;
using System.Collections.Generic;
using EM.Entities.Lookups;

namespace EM.Entities.Securities
{
    /// <summary>
    /// Represents a convertible security entity.
    /// </summary>
    public class EmsSeedCapital
    {
        public EmsSeedCapital()
        {
            // ReSharper disable VirtualMemberCallInConstructor
            InterestRates = new List<EmsVariableInterestRate>();
            InterestRateSchedules = new List<EMS_INTEREST_RATE_SCHEDULE>();
            SeedCapitalConversions = new List<EMS_SEEDCAPITAL_CONVERSIONS>();
            SeedCapitalIssuances = new List<EMS_SEEDCAPITAL_SECURITY_ISSUE>();
            // ReSharper enable VirtualMemberCallInConstructor
        }

        public string AccrualDays { get; set; }
        public decimal? AdditionalConversionCost { get; set; }
        public DateTime BoardApprovalDate { get; set; }
        public decimal CompanyId { get; set; }
        public decimal ConversionPrice { get; set; }
        public virtual BS__EMS_SECURITIES ConversionSecurity { get; set; }
        public decimal ConversionSecurityId { get; set; }
        public string ConvertAccruedInterest { get; set; }
        public DateTime? DebtMaturityDate { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public string FractionalSharePayoutMethod { get; set; }
        public decimal Id { get; set; }
        public string InterestCalculationFrequency { get; set; }
        public string InterestCompounding { get; set; }
        public string InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
        public virtual ICollection<EmsVariableInterestRate> InterestRates { get; set; }
        public virtual ICollection<EMS_INTEREST_RATE_SCHEDULE> InterestRateSchedules { get; set; }
        public string InterestRateVariesOverTime { get; set; }
        public decimal? LastModfiedCompanyId { get; set; }
        public DateTime? LastModifiedDateTime { get; set; }
        public decimal? LastModifiedRoleId { get; set; }
        public decimal? LastModifiedSalesRepId { get;set; }
        public decimal? LastModifiedUserId { get; set; }
        public decimal MaxAuthorizedPrincipal { get; set; }
        public decimal? PostMoneyValuation { get; set; }
        public decimal? PreMoneyValuation { get; set; }
        public string SecurityName { get; set; }
        public virtual BS__LOOKUP_VALUE SecurityType { get; set; }
        public decimal SecurityTypeId { get; set; }
        public virtual ICollection<EMS_SEEDCAPITAL_CONVERSIONS> SeedCapitalConversions { get; set; }
        public virtual ICollection<EMS_SEEDCAPITAL_SECURITY_ISSUE> SeedCapitalIssuances { get; set; }
        public int SeedCapitalStartingNumber { get; set; }
        public decimal SequenceNumber { get; set; }
        public string SingleInterestRate { get; set; }
        public decimal? ValuationCap { get; set; }
        public decimal ModelingConversionPrice { get; set; }
    }
}