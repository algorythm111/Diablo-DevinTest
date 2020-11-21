using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Analytics;
using EM.Entities.Lookups;

namespace EM.Entities.Securities
{
    /// <summary>
    /// Represents a convertible security entity.
    /// </summary>
    public class EMS_PROPOSED_SEEDCAPITAL
    {
        public EMS_PROPOSED_SEEDCAPITAL()
        {
            //InterestRates = new List<EmsVariableInterestRate>();
            //SeedCapitalConversions = new List<EMS_SEEDCAPITAL_CONVERSIONS>();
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

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal Id { get; set; }
        
        public string InterestCalculationFrequency { get; set; }
        public string InterestCompounding { get; set; }
        public string InterestPaymentMethod { get; set; }
        public decimal? InterestRate { get; set; }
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
        public int SeedCapitalStartingNumber { get; set; }
        public decimal SequenceNumber { get; set; }
        public decimal? ValuationCap { get; set; }

        //public virtual ICollection<EmsVariableInterestRate> InterestRates { get; set; }
        //public virtual ICollection<EMS_SEEDCAPITAL_CONVERSIONS> SeedCapitalConversions { get; set; }

        public virtual ICollection<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINK { get; set; } = new HashSet<EMS_OUTCOME_SCENARIO_LINK>();
    }
}