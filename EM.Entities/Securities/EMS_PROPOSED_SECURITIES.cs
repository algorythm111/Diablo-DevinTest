using EM.Entities.Analytics;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Securities
{
    [Table("EMS_PROPOSED_SECURITIES")]
    public partial class EMS_PROPOSED_SECURITIES
    {
        public decimal? COMPANYID { get; set; }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public decimal SECURITYID { get; set; }

        [StringLength(50)]
        public string SECURITYNAME { get; set; }

        public decimal? SECURITYTYPELOOKUPID { get; set; }

        [StringLength(1)]
        public string SERIES { get; set; }

        public decimal? AUTHORIZEDSHARES { get; set; }

        public decimal? CONVERSIONRATIO { get; set; }

        public decimal? OUTSTANDINGPUBLICSHARES { get; set; }

        public decimal? PARVALUE { get; set; }

        public DateTime? DATECREATED { get; set; }

        [StringLength(1)]
        public string VOTINGRIGHTS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? INTERESTRATE { get; set; }

        [StringLength(5)]
        public string CERTIFICATEPREFIX { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? NEXTCERTIFICATENUMBER { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? CONVERSIONSECURITYID { get; set; }

        public decimal? ADDITIONALCONVERSIONCOST { get; set; }

        public decimal? PRINCIPALSUM { get; set; }

        public decimal? DEBTTERMMONTHS { get; set; }

        public decimal? SEQUENCENUM { get; set; }

        public decimal? ORIGINALPRICE { get; set; }

        public decimal? CONVERSIONPRICE { get; set; }

        [StringLength(12)]
        public string CLIENTSECURITYID { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string DEFAULTMARKETPRICECOLUMN { get; set; }

        [StringLength(20)]
        public string XIEXCHANGEID { get; set; }

        [StringLength(20)]
        public string TICKERSYMBOL { get; set; }

        [StringLength(12)]
        public string ISIN { get; set; }

        public decimal SENIORITY { get; set; }

        public decimal? LIQUIDATIONPREFMULTIPLIER { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTICIPATION { get; set; }

        public decimal? PARTICIPATIONCAPMULTIPLE { get; set; }

        public DateTime? CLOSEDDATE { get; set; }

        [Required]
        [StringLength(30)]
        public string DIVIDENDSPAIDCONVERTIBLE { get; set; }

        [Required]
        [StringLength(1)]
        public string DIVIDENDSPAIDNONCONVERTIBLE { get; set; }

        [StringLength(1)]
        public string DIVIDENDCOMPOUNDING { get; set; }

        [Required]
        [StringLength(25)]
        public string DIVIDENDCOMPOUNDINGFREQUENCY { get; set; }

        public decimal DIVIDENDYIELD { get; set; }

        [StringLength(1)]
        public string ISDISPGENCERT { get; set; }

        [StringLength(1)]
        public string INCLUDEINBROKERINTERFACE { get; set; }

        public decimal? VOTINGMULTIPLE { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No (default)</remarks>
        [StringLength(1)]
        public string PARTICIPATIONCAP { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>F = Fixed Price Per Share (default), P = Percentage of Original Price</remarks>
        [StringLength(1)]
        public string PARTICIPATIONCAPBASIS { get; set; }

        /// <summary>
        /// Participant include dividends in CAP
        /// </summary>
        /// <remarks>Y = Yes, N = No (default)</remarks>
        [StringLength(1)]
        public string PARTICIPANTINCDIVINCAP { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string LIQUIDATIONPREFERENCE { get; set; }

        public decimal? LIQUIDATIONPREFPRICEPERSHARE { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string REDEMPTIONRIGHTS { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string DIVIDENDRIGHTS { get; set; }

        public string DIVIDENDPAYOUT { get; set; }

        public decimal? DIVIDENDRATE { get; set; }

        public string DIVIDENDACCURALDAYS { get; set; }

        [StringLength(1)]
        public string DIVIDENDSPAIDIN { get; set; } // enum

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No, NULL = Unspecified</remarks>
        [StringLength(1)]
        public string DIVIDENDPAIDUPONLIQUIDATION { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No, NULL = Unspecified</remarks>
        [StringLength(1)]
        public string DIVIDENDPAIDUPONCONVERSION { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No, NULL = Unspecified</remarks>
        [StringLength(1)]
        public string DIVIDENDPAIDUPONREDEMPTION { get; set; }

        public decimal? REDEMPTIONORIGISSUEPCT { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>F = Fixed Value (default), M = FMV of Common at Payout, C = Conversion Price</remarks>
        [StringLength(1)]
        public string DIVIDENDPAYMENTPRICECALC { get; set; }

        /// <summary>
        /// Fixed Value per share in dollars
        /// </summary>
        public decimal? DIVIDENDFIXEDVALUEPERSHARE { get; set; }

        /// <summary>
        /// Rights > Liquidation Rights Details > Preference
        /// </summary>
        /// <remarks>M = Fixed Multiple %, P = Fixed Price Per Share, V = Preference % Varies Over Time, NULL = Unspecified (default)</remarks>
        [StringLength(1)]
        public string LIQUIDATIONPREFPREFERENCE { get; set; }

        public decimal? POSTMONEYVALUATION { get; set; }

        public decimal? PREMONEYVALUATION { get; set; }

        public string STOCKEXCHANGECURRENCY { get; set; }

        public virtual ICollection<EMS_PROPOSED_SECURITY_AUTH_SHARES> EMS_PROPOSED_SECURITY_AUTH_SHARES { get; set; }
            = new HashSet<EMS_PROPOSED_SECURITY_AUTH_SHARES>();

        public virtual ICollection<EMS_PROPOSED_SECURITY_SCHEDULE> EMS_PROPOSED_SECURITY_SCHEDULE { get; set; }
            = new HashSet<EMS_PROPOSED_SECURITY_SCHEDULE>();

        public virtual ICollection<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINK { get; set; } 
            = new HashSet<EMS_OUTCOME_SCENARIO_LINK>();
    }
}
