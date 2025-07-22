using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.GrantAttribute;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("EMS_RS_AWARD")]
    public partial class EMS_RS_AWARD
    {
        public EMS_RS_AWARD()
        {
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            EMS_AWARD_LOAN = new HashSet<EMS_AWARD_LOAN>();
            EMS_DIV_EQUIVALENTS = new HashSet<EMS_DIV_EQUIVALENTS>();
            EMS_GRANT_DOCUMENT = new HashSet<EMS_GRANT_DOCUMENT>();
            EMS_RS_AWARD_CANCELLATION = new HashSet<EMS_RS_AWARD_CANCELLATION>();
            EMS_RS_AWARD_RELEASED = new HashSet<EMS_RS_AWARD_RELEASED>();
            EMS_RS_AWARD_PARAMETER = new HashSet<EMS_RS_AWARD_PARAMETER>();
            EMS_RSU_DEFERRAL = new HashSet<EMS_RSU_DEFERRAL>();
            EMS_RS_EXP_OVR = new HashSet<EMS_RS_EXP_OVR>();
            EMS_RS_FAIR_VALUE_DETAILS = new HashSet<EMS_RS_FAIR_VALUE_DETAILS>();
            EMS_RS_TAXABLE_EVENT = new HashSet<EMS_RS_TAXABLE_EVENT>();
            EMS_TRANCHE_ACCELERATION = new HashSet<EMS_TRANCHE_ACCELERATION>();
            EMS_RS_AWARD_TERM_ACTION = new HashSet<EMS_RS_AWARD_TERM_ACTION>();
            EMS_RS_AWARD_BANKING = new HashSet<EMS_RS_AWARD_BANKING>();
            EMS_RS_DTA_BALANCE = new HashSet<EMS_RS_DTA_BALANCE>();
            EMS_RS_AWARD_TX_PMNT_METHOD = new HashSet<EMS_RS_AWARD_TX_PMNT_METHOD>();
            EMS_STOCK_REPURCHASE = new HashSet<EMS_STOCK_REPURCHASE>();
            EMS_GRANT_ATTRIBUTE_RS_AWARDS = new HashSet<EMS_GRANT_ATTRIBUTE_RS_AWARD>();
            EMS_GRANT_TRANSFERS = new HashSet<EMS_GRANT_TRANSFER>();
            EMS_GRANT_MOBILITY_TAXATION = new HashSet<EMS_GRANT_MOBILITY_TAXATION>();
        }

        [Key]
        public decimal RSAWARDID { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? COMPANYID { get; set; }

        public DateTime? AWARDDATE { get; set; }

        public decimal? SHARESORUNITSISSUED { get; set; }

        [Required]
        [StringLength(5)]
        public string RESTRICTEDSTOCKTYPECODE { get; set; }

        public decimal? PURCHASEPRICE { get; set; }

        public decimal? VARIABLEOPTIONSCHEDID { get; set; }

        public decimal? MARKETPRICEATAWARD { get; set; }

        [StringLength(1)]
        public string WITHHOLDSHARESFORTAXESFLAG { get; set; }

        public decimal? VESTINGTEMPLATEID { get; set; }

        public decimal? VESTINGSCHEDULEID { get; set; }

        public DateTime? VESTINGSTARTDATE { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        public DateTime? RELEASEDATE { get; set; }

        [StringLength(1)]
        public string RELEASEATTERMINATIONFLAG { get; set; }

        [StringLength(1)]
        public string TAKE83BELECTION { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime? CANCELLATIONDATE { get; set; }

        [StringLength(25)]
        public string AWARDNUMBER { get; set; }

        public DateTime? CREATEDATE { get; set; }

        public decimal STOCKOPTIONPLANID { get; set; }

        public decimal? CASHTOWARDSFORFEITURES { get; set; }

        public decimal? FORFEITURERATE { get; set; }

        public DateTime? ELECTION83BFILINGDATE { get; set; }

        public DateTime? VESTINGSTOPDATE { get; set; }

        public DateTime? MATERIALMODIFICATIONDATE { get; set; }

        public DateTime? DELETEDATE { get; set; }

        [StringLength(250)]
        public string AWARDCOMMENT { get; set; }

        public DateTime? ACKNOWLEDGEMENTDATE { get; set; }

        [StringLength(1)]
        public string ACCOUNTINGMETHODCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string PAYTAXESWITHPROCEEDS { get; set; }

        [Required]
        [StringLength(1)]
        public string SELLSHARESUPONVESTING { get; set; }

        [Required]
        [StringLength(1)]
        public string CURRENTTAXELECTION { get; set; }

        public decimal MAXIMUMPOSSIBLEMULTIPLIER { get; set; }

        public decimal MINIMUMPOSSIBLEMULTIPLIER { get; set; }

        // this column is deprecated
        //public DateTime? DATEPERFORMANCEFACTORAPPLIEDX { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCELERATEVESTOVERRIDE { get; set; }

        [StringLength(1)]
        public string PARTICIPATEINEARNINGS { get; set; }

        public decimal? ACCELERATEVESTADDITIONALYEARS { get; set; }

        public decimal? CANCELLEDAWARDID { get; set; }

        [StringLength(5)]
        public string CANCELLEDAWARDTYPE { get; set; }

        public decimal? REGRANTAWARDID { get; set; }

        [StringLength(5)]
        public string REGRANTAWARDTYPE { get; set; }

        public decimal? CANCELLEDAWARDFV { get; set; }

        public decimal? GRANTPACKAGECODEID { get; set; }

        public decimal GRANTACTIONSETUPCODE { get; set; }

        public decimal? SPECIALINSTRUCTIONSCODE { get; set; }

        public decimal? GRANTACTIONSTATUSCODE { get; set; }

        public decimal? GRANTACTIONCHANGEUSERID { get; set; }

        public DateTime? GRANTACTIONCHANGEDATETIME { get; set; }

        [StringLength(1)]
        public string DIVEQUIV { get; set; }

        public decimal PERFAWARDTYPEID { get; set; }

        public decimal? PERFSCHEDULEID { get; set; }

        public decimal? FAIRVALUEATMOD { get; set; }

        public decimal? SHARESOUTSTANDINGATMOD { get; set; }

        public decimal SUSPENDVESTPROCESS { get; set; }

        public DateTime? SUSPENDEFFECTDATE { get; set; }

        public DateTime? SUSPENDRELEASEDATE { get; set; }

        [StringLength(5)]
        public string ORIGINALRSTYPECODE { get; set; }

        public decimal? ORIGINALSHARESAWARDED { get; set; }

        public decimal? ORIGINALMARKETPRICEATAWARD { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string SHOWPENDINGONPARTICIPANTPORTAL { get; set; }

        public decimal PERFTREATMENTTYPEID { get; set; }

        [StringLength(1)]
        public string GRANTLIFEMODEL { get; set; }

        [StringLength(1)]
        public string POSTADOPTEXPALLOC { get; set; }

        public DateTime? RETELIGIBILITYDATE { get; set; }
        public DateTime? TAXATIONREDATE { get; set; }

        public decimal PERCENTTODEFER { get; set; }

        [Required]
        [StringLength(10)]
        public string ROUNDINGRULETODEFER { get; set; }

        [StringLength(1)]
        public string EXPENSINGSTARTDATEFLAG { get; set; }

        [StringLength(10)]
        public string STRAIGHTLINEMETHOD { get; set; }

        public DateTime? GRANTACTIONACCEPTBYDATE { get; set; }

        [StringLength(1)]
        public string PIUVESTINGTYPE { get; set; } // T = time based, P = performance based

        [StringLength(1)]
        public string PIUDISTRIBUTIONMETHOD { get; set; } // C = Cash, S = Stock

        [StringLength(1)]
        public string PIUREQ100PCTVESTING { get; set; } // Y/N

        public decimal? GRANTPRICE { get; set; }

        public decimal? EXITVESTTRIGGERMULTIPLE { get; set; }

        public string TAXATIONRETIREMENTELIGIBLE { get; set; }
        public long? RULEUID { get; set; }
        public long? TAXATIONRULEUID { get; set; }
        public DateTime? RULEUIDLASTMODDATETIME { get; set; }
        public DateTime? TAXATIONRULEUIDLASTMODDATETIME { get; set; }
        public DateTime? AWARDEXPIRATIONDATE { get; set; }

        [StringLength(1)]
        public string CUSTOMEXPENSINGDATEFLAG { get; set; }

        [ForeignKey(nameof(TaxGroup))]
        public decimal? TAXGROUPLOOKUPID { get; set; }

        [StringLength(1)]
        public string FORFEITUREMETHOD { get; set; }

        [StringLength(1)]
        public string DONOTEXPENSE { get; set; }

        public string MOBILITYENABLED { get; set; }

        public string MERGINGANDACQUISATIONENABLED { get; set; }

        public int MOBILITYSETTING { get; set; }

        [StringLength(1)]
        public string ISTRANSFEREDGRANT { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual ICollection<EMS_AWARD_LOAN> EMS_AWARD_LOAN { get; set; }

        public virtual ICollection<EMS_DIV_EQUIVALENTS> EMS_DIV_EQUIVALENTS { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENT { get; set; }

        public virtual EMS_PERFORMANCE_AWARD_TYPE EMS_PERFORMANCE_AWARD_TYPE { get; set; }

        public virtual EMS_PERFORMANCE_TREATMENT_TYPE EMS_PERFORMANCE_TREATMENT_TYPE { get; set; }

        public virtual ICollection<EMS_RS_AWARD_CANCELLATION> EMS_RS_AWARD_CANCELLATION { get; set; }

        public virtual ICollection<EMS_RS_AWARD_RELEASED> EMS_RS_AWARD_RELEASED { get; set; }

        public virtual ICollection<EMS_RS_AWARD_PARAMETER> EMS_RS_AWARD_PARAMETER { get; set; }

        public virtual ICollection<EMS_RSU_DEFERRAL> EMS_RSU_DEFERRAL { get; set; }

        public virtual ICollection<EMS_RS_EXP_OVR> EMS_RS_EXP_OVR { get; set; }

        public virtual ICollection<EMS_RS_FAIR_VALUE_DETAILS> EMS_RS_FAIR_VALUE_DETAILS { get; set; }

        public virtual ICollection<EMS_RS_TAXABLE_EVENT> EMS_RS_TAXABLE_EVENT { get; set; }

        public virtual ICollection<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATION { get; set; }

        public virtual ICollection<EMS_RS_AWARD_TERM_ACTION> EMS_RS_AWARD_TERM_ACTION { get; set; }

        public virtual ICollection<EMS_RS_AWARD_BANKING> EMS_RS_AWARD_BANKING { get; set; }

        public virtual ICollection<EMS_RS_DTA_BALANCE> EMS_RS_DTA_BALANCE { get; set; }

        public virtual ICollection<EMS_RS_AWARD_TX_PMNT_METHOD> EMS_RS_AWARD_TX_PMNT_METHOD { get; set; }
        public virtual ICollection<EMS_STOCK_REPURCHASE> EMS_STOCK_REPURCHASE { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_RS_AWARD> EMS_GRANT_ATTRIBUTE_RS_AWARDS { get; set; }

        public virtual ICollection<EMS_RS_TERM_OVR> EMS_RS_TERM_OVR { get; set; } = new HashSet<EMS_RS_TERM_OVR>();
        public virtual ICollection<EMS_RS_TERM_RVS> EMS_RS_TERM_RVS { get; set; } = new HashSet<EMS_RS_TERM_RVS>();

        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE_RETIREMENTELIGIBILITY { get; set; }
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE_TAXATIONRETIREMENTELIGIBILITY { get; set; }

        [ForeignKey(nameof(GRANTPACKAGECODEID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }

        public virtual BS__LOOKUP_VALUE TaxGroup { get; set; }

        public virtual ICollection<EMS_GRANT_TRANSFER> EMS_GRANT_TRANSFERS { get; set; }

        public virtual ICollection<EMS_GRANT_MOBILITY_TAXATION> EMS_GRANT_MOBILITY_TAXATION { get; set; }
    }
}
