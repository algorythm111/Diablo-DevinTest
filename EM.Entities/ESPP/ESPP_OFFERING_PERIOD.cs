using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.ESPP
{
    [Table("ESPP_OFFERING_PERIOD")]
    public partial class ESPP_OFFERING_PERIOD
    {
        public ESPP_OFFERING_PERIOD()
        {
            ESPP_EMPLOYEE_ENROLLMENT = new HashSet<ESPP_EMPLOYEE_ENROLLMENT>();
            ESPP_ENROLLMENT_PERIOD = new HashSet<ESPP_ENROLLMENT_PERIOD>();
            ESPP_PURCHASE_PERIOD = new HashSet<ESPP_PURCHASE_PERIOD>();
        }

        [Key]
        public decimal OFFERINGPERIODID { get; set; }

        public decimal? ESPPPLANID { get; set; }

        public DateTime? OFFERINGBEGINDATE { get; set; }

        public DateTime? OFFERINGENDDATE { get; set; }

        public decimal? FAIRMARKETVALUEATGRANTDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public DateTime? EARLYCLOSEDATE { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? COMPANYID { get; set; }

        [StringLength(15)]
        public string USERCODE1 { get; set; }

        [StringLength(15)]
        public string USERCODE2 { get; set; }

        public decimal? OFFERINGDURATION { get; set; }

        public decimal? PURCHASEDURATION { get; set; }

        public decimal? DISCOUNTRATE { get; set; }

        public decimal? OFFERINGSHARELIMIT { get; set; }

        public decimal? PURCHASESHARELIMIT { get; set; }

        public decimal? SINGLECONTRIBUTIONLIMIT { get; set; }

        public decimal? TOTALCASHCONTRIBUTIONLIMIT { get; set; }

        public decimal? COMPANYLIMITPERPURCHASE { get; set; }
        public decimal? ANNUALSHARESLIMIT { get; set; }
        public decimal? ANNUALCASHCONTRIBUTIONLIMIT { get; set; }

        [StringLength(1)]
        public string CALENDARFISCALYEAR { get; set; }

        [StringLength(1)]
        public string ROLLFORWARDON { get; set; }

        [StringLength(1)]
        public string APPLYMIDCYCLECHANGETO { get; set; }

        [Required]
        [StringLength(1)]
        public string USEEASIFORELIGIBILITY { get; set; }

        [Required]
        [StringLength(50)]
        public string OFFERINGPERIODNUM { get; set; }

        [StringLength(1)]
        public string ROLL_FORWARD_TO_NEW_OFFERING { get; set; }

        public decimal? CEASE_PARTICIPATE_SEL_GROUP { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP1_TEXT { get; set; }

        [StringLength(4000)]
        public string SEL_GROUP2_TEXT { get; set; }

        [StringLength(1000, MinimumLength = 0)]
        [MaxLength]
        public string SEL_GROUP3_SUSPEND_TEXT { get; set; }

        [StringLength(1000, MinimumLength = 0)]
        [MaxLength]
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
        public int? SEL_GROUP4_WITHDRAW_DAYS { get; set; }

        [StringLength(1)]
        public string TERM_CONTRIB_TREATMENT { get; set; }

        public decimal? GRANTPACKAGECODEID { get; set; }

        [StringLength(1)]
        public string WITHDRAWALSALLOWED { get; set; }

        [StringLength(1)]
        public string INCL_SUSPEND_IN_DECREASE { get; set; }

        [StringLength(1)]
        public string LOCKOUTPERIOD_ALLOWWITHDRAW { get; set; }

        [StringLength(1)]
        public string OFFERINGUNITS { get; set; }

        public virtual ICollection<ESPP_EMPLOYEE_ENROLLMENT> ESPP_EMPLOYEE_ENROLLMENT { get; set; }

        public virtual ICollection<ESPP_ENROLLMENT_PERIOD> ESPP_ENROLLMENT_PERIOD { get; set; }

        public virtual ESPP_PLAN ESPP_PLAN { get; set; }

        public virtual ICollection<ESPP_PURCHASE_PERIOD> ESPP_PURCHASE_PERIOD { get; set; }
        public DateTime? RESETDATE { get; set; }

        [StringLength(1)]
        public string ALLOW_FRACTIONAL_PENNY_TRANS { get; set; }
        [StringLength(1)]
        public string ESPP_SALE_RESTRICTION_ENABLED { get; set; }
        [StringLength(1)]
        public string ESPP_RESTRICTION_TERM_ENABLED { get; set; }
        public int ESPP_SALE_RESTRICTION_DAYS { get; set; }
        public int ESPP_SALE_RESTRICTION_MONTHS { get; set; }
        public int ESPP_SALE_RESTRICTION_YEARS { get; set; }
    }
}
