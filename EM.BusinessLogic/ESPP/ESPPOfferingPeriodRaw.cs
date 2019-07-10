using System;

namespace EM.BusinessLogic.ESPP
{
    public class ESPPOfferingPeriodRaw
    {
        public string ALLOW_AMOUNT_CONTRIB { get; set; }
        public string ALLOW_PERCENT_CONTRIB { get; set; }
        public decimal? AMOUNT_CONTRIB_MAX { get; set; }
        public decimal? AMOUNT_CONTRIB_MIN { get; set; }
        public decimal? ANNUALCASHCONTRIBUTIONLIMIT { get; set; }
        public decimal? ANNUALSHARESLIMIT { get; set; }
        public string APPLYMIDCYCLECHANGETO { get; set; }
        public string CALENDARFISCALYEAR { get; set; }
        public decimal? CEASE_PARTICIPATE_SEL_GROUP { get; set; }
        public decimal? COMPANYLIMITPERPURCHASE { get; set; }
        public string DESCRIPTION { get; set; }
        public decimal? DISCOUNTRATE { get; set; }
        public decimal? ESPPPLANID { get; set; }
        public decimal? FAIRMARKETVALUEATGRANTDATE { get; set; }
        public decimal? GRANTPACKAGECODEID { get; set; }
        public string INCL_SUSPEND_IN_DECREASE { get; set; }
        public string LOCKOUT_PERIOD_TEXT { get; set; }
        public decimal? LOCKOUT_PRIOR_TO_PP_DAYS { get; set; }
        public string LOCKOUTPERIOD_ALLOWWITHDRAW { get; set; }
        public decimal? MID_CYCLE_CHNG_ALLOWED_TIMES { get; set; }
        public string MID_CYCLE_CHANGES_ALLOWED { get; set; }
        public decimal? MID_CYCLE_DEC_ALLOWED_TIMES { get; set; }
        public string MID_CYCLE_DECREASE_ALLOWED { get; set; }
        public decimal? MID_CYCLE_INC_ALLOWED_TIMES { get; set; }
        public string MID_CYCLE_INCREASE_ALLOWED { get; set; }
        public DateTime? OFFERINGBEGINDATE { get; set; }
        public decimal? OFFERINGDURATION { get; set; }
        public string OFFERINGUNITS { get; set; }
        public DateTime? OFFERINGENDDATE { get; set; }
        public decimal OFFERINGPERIODID { get; set; }
        public string OFFERINGPERIODNUM { get; set; }
        public decimal? OFFERINGSHARELIMIT { get; set; }
        public string PAYROLL_DEDUCT_ELEC_TEXT { get; set; }
        public decimal? PERCENT_CONTRIB_MAX { get; set; }
        public decimal? PERCENT_CONTRIB_MIN { get; set; }
        public decimal? PURCHASEDURATION { get; set; }
        public decimal? PURCHASESHARELIMIT { get; set; }
        public DateTime? RESETDATE { get; set; }
        public string ROLLFORWARDON { get; set; }
        public decimal? ROLLFWDTOOP { get; set; }
        public string ROLL_FORWARD_TO_NEW_OFFERING { get; set; }
        public string SEL_GROUP1_TEXT { get; set; }
        public string SEL_GROUP2_TEXT { get; set; }
        public string SEL_GROUP3_SUSPEND_TEXT { get; set; }
        public string SEL_GROUP3_WITHDRAW_TEXT { get; set; }
        public decimal? SEL_GROUP4_WITHDRAW_DAYS { get; set; }
        public decimal? SINGLECONTRIBUTIONLIMIT { get; set; }
        public string TERM_CONTRIB_TREATMENT { get; set; }
        public decimal? TOTALCASHCONTRIBUTIONLIMIT { get; set; }
        public string USEEASIFORELIGIBILITY { get; set; }
        public string USERCODE1 { get; set; }
        public string USERCODE2 { get; set; }
        public string WITHDRAWALSALLOWED { get; set; }
    }
}
