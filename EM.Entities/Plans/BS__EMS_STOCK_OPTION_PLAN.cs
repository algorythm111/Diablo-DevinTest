using EM.Entities.Awards;
using EM.Entities.BatchStatus;
using EM.Entities.Securities;
using EM.Entities.Termination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Plans
{
    [Table("BS__EMS_STOCK_OPTION_PLAN")]
    public partial class BS__EMS_STOCK_OPTION_PLAN
    {
        public BS__EMS_STOCK_OPTION_PLAN()
        {
            BS__EMS_OPTION_GRANT = new HashSet<BS__EMS_OPTION_GRANT>();
            BS__EMS_OPTION_GRANT_NEXT_NUM = new HashSet<BS__EMS_OPTION_GRANT_NEXT_NUM>();
            BS__EMS_PLAN_RESERVE_SHARES = new HashSet<BS__EMS_PLAN_RESERVE_SHARES>();
            BS__EMS_RESTRICTION_EXEMPTED = new HashSet<BS__EMS_RESTRICTION_EXEMPTED>();
            BS__EMS_STK_OPT_PLAN_PROVISION = new HashSet<BS__EMS_STK_OPT_PLAN_PROVISION>();
            EMS_PLAN_PAYMENT_METHOD = new HashSet<EMS_PLAN_PAYMENT_METHOD>();
            EMS_ROUNDING = new HashSet<EMS_ROUNDING>();
            EMS_RS_TAX_PMNT_METHOD = new HashSet<EMS_RS_TAX_PMNT_METHOD>();
            EMS_RS_AWARD = new HashSet<EMS_RS_AWARD>();
            EMS_TRANCHE_ACCELERATION = new HashSet<EMS_TRANCHE_ACCELERATION>();
            EMS_PLAN_FMV_DEFINITION = new HashSet<EMS_PLAN_FMV_DEFINITION>();
            EMS_PLAN_TERM_ACTION = new HashSet<EMS_PLAN_TERM_ACTION>();
            EMS_PLAN_TERM_PROVISION = new HashSet<EMS_PLAN_TERM_PROVISION>();
            EMS_PERF_SCHEDULE_2_PLAN = new HashSet<EMS_PERF_SCHEDULE_2_PLAN>();
            EMS_PLAN_RESERVE_FACTOR = new HashSet<EMS_PLAN_RESERVE_FACTOR>();
            EMS_DIV_EQUIV_PAYMENT = new HashSet<EMS_DIV_EQUIV_PAYMENT>();
            EMS_PLAN_DIV_EQUIV = new HashSet<EMS_PLAN_DIV_EQUIV>();
            EMS_RS_SHARE_DISTRIBUTIONS = new HashSet<EMS_RS_SHARE_DISTRIBUTION>();
            EMS_PLAN_RS_SHARE_TAX_ITEMS = new HashSet<EMS_PLAN_RS_SHARE_TAX_ITEMS>();
        }

        [Key]
        public decimal STOCKOPTIONPLANID { get; set; }

        public decimal? SECURITYID { get; set; }

        [StringLength(50)]
        public string STOCKOPTIONPLANNAME { get; set; }

        [StringLength(50)]
        public string CLIENTPLANNAME { get; set; }

        public DateTime? EFFECTIVEDATE { get; set; }

        [StringLength(1)]
        public string PRICINGMODEL { get; set; }

        public decimal? EXPIRATIONYEARS { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        [StringLength(1)]
        public string NEXTGRANTNBRLOCATION { get; set; }

        [StringLength(1)]
        public string GRANTNBRPREFIXLOCATION { get; set; }

        [StringLength(1)]
        public string GRANTNBRSUFFIXLOCATION { get; set; }

        [StringLength(5)]
        public string GRANTNBRPREFIX { get; set; }

        [StringLength(5)]
        public string GRANTNBRSUFFIX { get; set; }

        [StringLength(1)]
        public string USEDIVIDENDINPRICING { get; set; }

        [StringLength(1)]
        public string ALLOWTAXWHSHARES { get; set; }

        public decimal? SEQUENCENUM { get; set; }

        [StringLength(1)]
        public string EXPENSEALLOCATIONMETHOD { get; set; }

        [StringLength(1)]
        public string COMPUTEVOLATILITYDYNAMICALLY { get; set; }

        public decimal? DYNAMICVOLATILITYYEARS { get; set; }

        [StringLength(10)]
        public string CLIENTOPTIONPLANID { get; set; }

        [StringLength(1)]
        public string LIMITSAMEDAYSALE { get; set; }

        [StringLength(1)]
        public string PREADOPTIONEXPALLOCMETHOD { get; set; }

        [StringLength(1)]
        public string GRANTLIFEMODEL { get; set; }

        [StringLength(1)]
        public string FVASOFGRANTORVESTSTARTDATE { get; set; }

        [StringLength(1)]
        public string RELEASETERM_TYPE { get; set; }

        public DateTime? RELEASETERM_DATE { get; set; }

        public decimal? RELEASETERM_YEARS { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string ACCELERATEVESTINGATRETIREMENT { get; set; }

        [StringLength(1)]
        public string SHAREHOLDERAPPROVED { get; set; }

        [StringLength(1)]
        public string FMVGRANTDATEMETHOD { get; set; }

        [StringLength(5)]
        public string VESTROUNDING { get; set; }

        [Required]
        [StringLength(1)]
        public string OPTUSESALEPRICESELLALLFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string OPTUSESALEPRICESTCFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string RSUSESALEPRICESELLALLFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string RSUSESALEPRICESTCFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCELERATEVESTOVERRIDE { get; set; }

        public decimal ACCELERATEVESTADDITIONALYEARS { get; set; }

        public decimal GRANTACTIONSETUPCODE { get; set; }

        [StringLength(10)]
        public string STRAIGHTLINEMETHOD { get; set; }

        [StringLength(1)]
        public string PARTICIPATEINEARNINGS { get; set; }

        [StringLength(1)]
        public string CALCSHARESGRANTEDFROMSALARY { get; set; }

        [StringLength(1000)]
        public string RSPORTALSELECTTAXELECTIONMSG { get; set; }

        [StringLength(1000)]
        public string RSPORTALCURRENTTAXELECTIONMSG { get; set; }

        [StringLength(1000)]
        public string RSPORTALSUBMITTAXELECTIONMSG { get; set; }

        [StringLength(1)]
        public string WHENTOAPPLYDEFAULTTAXMETHOD { get; set; }

        [StringLength(1)]
        public string EXPENSINGSTARTDATEFLAG { get; set; }

        public decimal EXERCISEPACKAGECODEID { get; set; }

        [StringLength(1)]
        public string EXPENSEALLOCATIONMETHOD4PERF { get; set; }

        public decimal SHAREPRECISION { get; set; }

        [StringLength(1)]
        public string PIUVESTINGTYPE { get; set; } // T = time based, P = performance based

        [StringLength(1)]
        public string PIUDISTRIBUTIONMETHOD { get; set; } // C = Cash, S = Stock

        [StringLength(1)]
        public string PIUWITHHOLDDISTATPAYOUT { get; set; } // Y/N

        [StringLength(1)]
        public string PIUREQ100PCTVESTING { get; set; } // Y/N

        [StringLength(1)]
        public string PIUCASHDISTACCOUNTINGTYPE { get; set; } // B = Black Scholes Model, I = Intrinsic Value Method

        [StringLength(1)]
        public string PIUCASHDISTACCOUNTINGMETHOD { get; set; } // V = Variable, F = Fixed

        [StringLength(1)]
        public string PIUSTOCKDISTACCOUNTINGTYPE { get; set; } // B = Black Scholes Model, I = Intrinsic Value Method

        [StringLength(1)]
        public string PIUSTOCKDISTACCOUNTINGMETHOD { get; set; } // V = Variable, F = Fixed

        public string PIUINCLUDEREPURCHASEDSHARES { get; set; } // Y/N

        [StringLength(1)]
        public string USE_CALCVOLATILITYDYNAMIC { get; set; }

        [StringLength(1)]
        public string CASHEXERCISEPERMITTED { get; set; }

        [StringLength(1)]
        public string VESTINGOCCURS { get; set; }

        [StringLength(1)]
        public string VESTINGACCELERATES { get; set; }

        public decimal? ACCELERATIONPERCENT { get; set; }

        [StringLength(1)]
        public string ENABLEPIU { get; set; } // Y/N

        [StringLength(3)]
        public string PLANCURRENCY { get; set; }
        public int? CANCELLATIONEXPENSETREATMENT { get; set; }

        public virtual ICollection<EMS_RS_SHARE_DISTRIBUTION> EMS_RS_SHARE_DISTRIBUTIONS { get; set; }

        public virtual ICollection<EMS_PLAN_RS_SHARE_TAX_ITEMS> EMS_PLAN_RS_SHARE_TAX_ITEMS { get; set; }

        public virtual ICollection<BS__EMS_OPTION_GRANT> BS__EMS_OPTION_GRANT { get; set; }

        public virtual ICollection<BS__EMS_OPTION_GRANT_NEXT_NUM> BS__EMS_OPTION_GRANT_NEXT_NUM { get; set; }

        public virtual ICollection<BS__EMS_PLAN_RESERVE_SHARES> BS__EMS_PLAN_RESERVE_SHARES { get; set; }

        public virtual ICollection<BS__EMS_RESTRICTION_EXEMPTED> BS__EMS_RESTRICTION_EXEMPTED { get; set; }

        public virtual BS__EMS_SECURITIES BS__EMS_SECURITIES { get; set; }

        public virtual ICollection<BS__EMS_STK_OPT_PLAN_PROVISION> BS__EMS_STK_OPT_PLAN_PROVISION { get; set; }

        public virtual ICollection<EMS_PLAN_PAYMENT_METHOD> EMS_PLAN_PAYMENT_METHOD { get; set; }

        public virtual ICollection<EMS_ROUNDING> EMS_ROUNDING { get; set; }

        public virtual ICollection<EMS_RS_TAX_PMNT_METHOD> EMS_RS_TAX_PMNT_METHOD { get; set; }

        public virtual ICollection<EMS_RS_AWARD> EMS_RS_AWARD { get; set; }

        public virtual ICollection<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATION { get; set; }

        public virtual ICollection<EMS_PLAN_FMV_DEFINITION> EMS_PLAN_FMV_DEFINITION { get; set; }

        public virtual ICollection<EMS_PLAN_TERM_ACTION> EMS_PLAN_TERM_ACTION { get; set; }

        public virtual ICollection<EMS_PLAN_TERM_PROVISION> EMS_PLAN_TERM_PROVISION { get; set; }

        public virtual ICollection<EMS_PERF_SCHEDULE_2_PLAN> EMS_PERF_SCHEDULE_2_PLAN { get; set; }

        public virtual ICollection<EMS_PLAN_RESERVE_FACTOR> EMS_PLAN_RESERVE_FACTOR { get; set; }

        public virtual ICollection<EMS_DIV_EQUIV_PAYMENT> EMS_DIV_EQUIV_PAYMENT { get; set; }

        public virtual ICollection<EMS_PLAN_DIV_EQUIV> EMS_PLAN_DIV_EQUIV { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }

        [InverseProperty(nameof(EMS_TERM_RULE_PLAN.BS__EMS_STOCK_OPTION_PLAN))]
        public virtual ICollection<EMS_TERM_RULE_PLAN> TerminationRules { get; set; } = new HashSet<EMS_TERM_RULE_PLAN>();

    }
}
