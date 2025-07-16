using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.Entities.Securities;

namespace EM.Entities.ESPP
{
    [Table("ESPP_PLAN")]
    public partial class ESPP_PLAN
    {
        public ESPP_PLAN()
        {
            ESPP_OFFERING_PERIOD = new HashSet<ESPP_OFFERING_PERIOD>();
            ESPP_PAYROLL_ELECTION = new HashSet<ESPP_PAYROLL_ELECTION>();
            ESPP_PURCHASE = new HashSet<ESPP_PURCHASE>();
            ESPP_PLAN_RESERVE_SHARES = new HashSet<ESPP_PLAN_RESERVE_SHARES>();
            ESPP_RNDG_AND_PRCSN = new HashSet<ESPP_RNDG_AND_PRCSN>();
            ESPP_YR_CONTRIBS = new HashSet<ESPP_YR_CONTRIBS>();
            ESPP_PLAN_FMV_DEFINITION = new HashSet<ESPP_PLAN_FMV_DEFINITION>();
        }

        [Key]
        public decimal ESPPPLANID { get; set; }

        public decimal? SECURITYID { get; set; }

        [StringLength(150)]
        public string ESPPPLANNAME { get; set; }

        [StringLength(150)]
        public string ESPPCLIENTPLANNAME { get; set; }

        public decimal? ESPPPLANNUM { get; set; }

        public DateTime? EFFECTIVEDATE { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public decimal? OFFERINGDURATION { get; set; }

        public decimal? PURCHASEDURATION { get; set; }

        [StringLength(1)]
        public string PRICEBASISCODE { get; set; }

        public decimal? DISCOUNTRATE { get; set; }

        public decimal? OFFERINGSHARELIMIT { get; set; }

        public decimal? PURCHASESHARELIMIT { get; set; }

        public decimal? TOTALCASHCONTRIBUTIONLIMIT { get; set; }

        public decimal? SINGLECONTRIBUTIONLIMIT { get; set; }

        public decimal? ANNUALSHARESLIMIT { get; set; }
        public decimal? ANNUALCASHCONTRIBUTIONLIMIT { get; set; }

        [StringLength(1)]
        public string CALENDARFISCALYEAR { get; set; }

        [StringLength(1)]
        public string ROLLFORWARDON { get; set; }

        [StringLength(1)]
        public string APPLYMIDCYCLECHANGETO { get; set; }

        public decimal? COMPANYLIMITPERPURCHASE { get; set; }

        [StringLength(1)]
        public string QUALIFIED423PLAN { get; set; }

        public DateTime? ENTRYDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string BLACKSCHOLESCALCTYPE { get; set; }

        [StringLength(1)]
        public string REFUNDABLE { get; set; }

        [StringLength(1)]
        public string LIMITCONTRIBTYPE { get; set; }

        [Required]
        [StringLength(1)]
        public string HYPERBOLICFORFEITURERATE { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCOUNTINGCHOICE { get; set; }

        [StringLength(50)]
        public string CLIENTESPPPLANID { get; set; }

        [Required]
        [StringLength(1)]
        public string USEEASIFORELIGIBILITY { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWRESET { get; set; }

        public decimal? GRANTDATEDEF { get; set; }

        [StringLength(1)]
        public string OVERLIMITREFUND { get; set; }

        [StringLength(1)]
        public string FRACTIONREFUND { get; set; }

        [Required]
        [StringLength(1)]
        public string INCLUDEINTEXPENSE { get; set; }

        [StringLength(50)]
        public string CLIENTPLANIDUBS { get; set; }

        [StringLength(1)]
        public string ROLL_FORWARD_TO_NEW_OFFERING { get; set; }

        public decimal? CEASE_PARTICIPATE_SEL_GROUP { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP1_TEXT { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP2_TEXT { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP3_SUSPEND_TEXT { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP3_WITHDRAW_TEXT { get; set; }

        [StringLength(1)]
        public string ALLOW_PERCENT_CONTRIB { get; set; }

        [StringLength(1)]
        public string ALLOW_AMOUNT_CONTRIB { get; set; }

        public decimal? PERCENT_CONTRIB_MIN { get; set; }

        public decimal? PERCENT_CONTRIB_MAX { get; set; }

        public decimal? AMOUNT_CONTRIB_MIN { get; set; }

        public decimal? AMOUNT_CONTRIB_MAX { get; set; }

        [StringLength(4000)]
        public string PAYROLL_DEDUCT_ELEC_TEXT { get; set; }

        public decimal? LOCKOUT_PRIOR_TO_PP_DAYS { get; set; }

        [StringLength(4000)]
        public string LOCKOUT_PERIOD_TEXT { get; set; }

        [StringLength(1)]
        public string MID_CYCLE_INCREASE_ALLOWED { get; set; }

        [StringLength(1)]
        public string MID_CYCLE_DECREASE_ALLOWED { get; set; }

        public decimal? MID_CYCLE_INC_ALLOWED_TIMES { get; set; }

        public decimal? MID_CYCLE_DEC_ALLOWED_TIMES { get; set; }

        [StringLength(1)]
        public string MID_CYCLE_CHANGES_ALLOWED { get; set; }

        public decimal? MID_CYCLE_CHNG_ALLOWED_TIMES { get; set; }

        public decimal? SEL_GROUP4_WITHDRAW_DAYS { get; set; }


        [StringLength(1)]
        public string TERM_CONTRIB_TREATMENT { get; set; }

        [StringLength(1)]
        public string WITHDRAWALSALLOWED { get; set; }

        [StringLength(1)]
        public string LOCKOUTPERIOD_ALLOWWITHDRAW { get; set; }

        [StringLength(1)]
        public string INCL_SUSPEND_IN_DECREASE { get; set; }

        [StringLength(1)]
        public string OFFERINGUNITS { get; set; }

        [Required]
        [StringLength(1)]
        public string RESTRICTTOSINGLEOFFERINGPERIOD { get; set; }
        [StringLength(1)]
        public string ALLOW_FRACTIONAL_PENNY_TRANS { get; set; }
        public string ALLOW25KFORNOTAPPROVEDPLAN { get; set; }

        [StringLength(10)]
        public string STRAIGHTLINEMETHOD { get; set; }

        [StringLength(1)]
        public string EXPORTOPENENROLLMENTELECTIONS { get; set; }

        public string PLANCURRENCY { get; set; }

        [StringLength(1)]
        public string USESHAREWITHHOLDING { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<ESPP_OFFERING_PERIOD> ESPP_OFFERING_PERIOD { get; set; }

        public virtual ICollection<ESPP_PAYROLL_ELECTION> ESPP_PAYROLL_ELECTION { get; set; }

        public virtual ICollection<ESPP_PURCHASE> ESPP_PURCHASE { get; set; }

        public virtual ICollection<ESPP_PLAN_RESERVE_SHARES> ESPP_PLAN_RESERVE_SHARES { get; set; }

        public virtual ICollection<ESPP_RNDG_AND_PRCSN> ESPP_RNDG_AND_PRCSN { get; set; }

        public virtual ICollection<ESPP_YR_CONTRIBS> ESPP_YR_CONTRIBS { get; set; }

        public virtual ICollection<ESPP_PLAN_FMV_DEFINITION> ESPP_PLAN_FMV_DEFINITION { get; set; }
    }
}
