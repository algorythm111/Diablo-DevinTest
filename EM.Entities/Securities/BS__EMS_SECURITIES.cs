using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Companies;
using EM.Entities.ESPP;
using EM.Entities.Lookups;
using EM.Entities.Plans;

namespace EM.Entities.Securities
{
    [Table("BS__EMS_SECURITIES")]
    public partial class BS__EMS_SECURITIES
    {
        public BS__EMS_SECURITIES()
        {
            BS__EMS_BLACKOUT_PERIOD = new HashSet<BS__EMS_BLACKOUT_PERIOD>();
            BS__EMS_DIVIDEND = new HashSet<BS__EMS_DIVIDEND>();
            BS__EMS_SAR = new HashSet<BS__EMS_SAR>();
            BS__EMS_SECURITIES_AUTH_SHARES = new HashSet<BS__EMS_SECURITIES_AUTH_SHARES>();
            EMS_BLACKOUT_PERIOD = new HashSet<EMS_BLACKOUT_PERIOD>();
            BS__EMS_SECURITIES1 = new HashSet<BS__EMS_SECURITIES>();
            EMS_DIVIDEND = new HashSet<EMS_DIVIDEND>();
            EMS_DIVIDEND_TRANSACT = new HashSet<EMS_DIVIDEND_TRANSACT>();
            EMS_LTEIP_PLAN = new HashSet<EMS_LTEIP_PLAN>();
            BS__EMS_STOCK_OPTION_PLAN = new HashSet<BS__EMS_STOCK_OPTION_PLAN>();
            EMS_PLAN = new HashSet<EMS_PLAN>();
            BS__EMS_SECURITY_MARKET_PRICE = new HashSet<BS__EMS_SECURITY_MARKET_PRICE>();
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            BS__EMS_SECURITY_SPLIT = new HashSet<BS__EMS_SECURITY_SPLIT>();
            BS__EMS_VOLATILITY = new HashSet<BS__EMS_VOLATILITY>();
            EMS_VOLATILITY_RATE = new HashSet<EMS_VOLATILITY_RATE>();
            BS__EMS_WARRANT = new HashSet<BS__EMS_WARRANT>();
            ESPP_PLAN = new HashSet<ESPP_PLAN>();
            ESPP_VOLATILITY_RATE = new HashSet<ESPP_VOLATILITY_RATE>();
            EMS_COMPANY_EXTENDED = new HashSet<EMS_COMPANY_EXTENDED>();
            BS__EMS_SECURITY_SCHEDULE = new HashSet<BS__EMS_SECURITY_SCHEDULE>();
        }

        public decimal? COMPANYID { get; set; }

        [Key]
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

        public DateTime? LIQUIDATIONPREFBEGINDATE { get; set; }

        public DateTime? LIQUIDATIONPREFEXPIRATIONDATE { get; set; }

        public decimal? LIQUIDATIONPREFPRICEPERSHARE { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string LIQUIDATIONPREFVARIESOVERTIME { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string REDEMPTIONRIGHTS { get; set; }

        public decimal? REDEMPTIONMULTIPLE { get; set; }

        public DateTime? REDEMPTIONBEGINDATE { get; set; }

        public DateTime? REDEMPTIONEXPIRATIONDATE { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string REDEMPTIONVARIESOVERTIME { get; set; }

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No</remarks>
        [StringLength(1)]
        public string DIVIDENDRIGHTS { get; set; }

        public string DIVIDENDPAYOUT { get; set; }
        
        public decimal? DIVIDENDRATE { get; set; }

        public string DIVIDENDACCURALDAYS { get; set; }

        public DateTime? DIVIDENDSTARTDATE { get; set; }

        public DateTime? DIVIDENDEXPIRATIONDATE { get; set; }

        [StringLength(1)]
        public string DIVIDENDSPAIDIN { get; set; } // enum

        /// <summary>
        /// </summary>
        /// <remarks>Y = Yes, N = No, NULL = Unspecified</remarks>
        [StringLength(1)]
        public string DIVIDENDRATEVARIESOVERTIME { get; set; }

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


        public virtual ICollection<BS__EMS_SECURITY_SCHEDULE> BS__EMS_SECURITY_SCHEDULE { get; set; }

        public virtual ICollection<BS__EMS_BLACKOUT_PERIOD> BS__EMS_BLACKOUT_PERIOD { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_DIVIDEND> BS__EMS_DIVIDEND { get; set; }

        public virtual ICollection<BS__EMS_SAR> BS__EMS_SAR { get; set; }

        public virtual ICollection<BS__EMS_SECURITIES_AUTH_SHARES> BS__EMS_SECURITIES_AUTH_SHARES { get; set; }

        public virtual ICollection<EMS_BLACKOUT_PERIOD> EMS_BLACKOUT_PERIOD { get; set; }

        public virtual ICollection<BS__EMS_SECURITIES> BS__EMS_SECURITIES1 { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES2 { get; set; }

        public virtual ICollection<EMS_DIVIDEND> EMS_DIVIDEND { get; set; }

        public virtual ICollection<EMS_DIVIDEND_TRANSACT> EMS_DIVIDEND_TRANSACT { get; set; }

        public virtual ICollection<EMS_LTEIP_PLAN> EMS_LTEIP_PLAN { get; set; }

        public virtual ICollection<BS__EMS_STOCK_OPTION_PLAN> BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual ICollection<EMS_PLAN> EMS_PLAN { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_MARKET_PRICE> BS__EMS_SECURITY_MARKET_PRICE { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_SPLIT> BS__EMS_SECURITY_SPLIT { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual ICollection<BS__EMS_VOLATILITY> BS__EMS_VOLATILITY { get; set; }

        public virtual ICollection<EMS_VOLATILITY_RATE> EMS_VOLATILITY_RATE { get; set; }

        public virtual ICollection<BS__EMS_WARRANT> BS__EMS_WARRANT { get; set; }

        public virtual ICollection<ESPP_PLAN> ESPP_PLAN { get; set; }

        public virtual ICollection<ESPP_VOLATILITY_RATE> ESPP_VOLATILITY_RATE { get; set; }

        public virtual ICollection<EMS_COMPANY_EXTENDED> EMS_COMPANY_EXTENDED { get; set; }
        public decimal? POSTMONEYVALUATION { get; set; }
        public decimal? PREMONEYVALUATION { get; set; }
    }
}
