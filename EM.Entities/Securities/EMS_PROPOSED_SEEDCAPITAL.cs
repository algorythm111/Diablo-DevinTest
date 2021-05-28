using EM.Entities.Analytics;
using EM.Entities.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    /// <summary>
    /// Represents a convertible security entity.
    /// </summary>
    [Table("EMS_PROPOSED_SEEDCAPITAL")]
    public class EMS_PROPOSED_SEEDCAPITAL
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal ID { get; set; }

        public string ACCRUALDAYS { get; set; }

        public decimal? ADDITIONALCONVERSIONCOST { get; set; }

        public DateTime BOARDAPPROVALDATE { get; set; }

        public decimal COMPANYID { get; set; }

        public decimal CONVERSIONPRICE { get; set; }

        public decimal CONVERSIONSECURITYID { get; set; }

        public string CONVERTACCRUEDINTEREST { get; set; }

        public DateTime? DEBTMATURITYDATE { get; set; }

        public decimal? DISCOUNTPERCENTAGE { get; set; }

        public string FRACTIONALSHAREPAYOUTMETHOD { get; set; }
        
        public string INTERESTCALCULATIONFREQUENCY { get; set; }

        public string INTERESTCOMPOUNDING { get; set; }

        public string INTERESTPAYMENTMETHOD { get; set; }

        public decimal? INTERESTRATE { get; set; }

        public string INTERESTRATEVARIES { get; set; }

        public decimal? LASTMODCOMPANYID { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get;set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal MAXAUTHORIZEDPRINCIPAL { get; set; }

        public decimal? POSTMONEYVALUATION { get; set; }

        public decimal? PREMONEYVALUATION { get; set; }

        public string SECURITYNAME { get; set; }

        public decimal SECURITYTYPELOOKUPID { get; set; }

        public int SEEDCAPITALSTARTNUMBER { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public decimal SEQUENCENUM { get; set; }
        public string SINGLEINTERESTRATE { get; set; }

        public decimal? VALUATIONCAP { get; set; }

        public decimal MODELINGCONVERSIONPRICE { get; set; }

        public virtual BS__LOOKUP_VALUE SecurityType { get; set; }

        public virtual BS__EMS_SECURITIES ConversionSecurity { get; set; }

        public virtual ICollection<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINK { get; set; }  = new List<EMS_OUTCOME_SCENARIO_LINK>();
    }
}
