using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Exercises;
using EM.Entities.GrantAttribute;
using EM.Entities.Lookups;
using EM.Entities.Plans;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EM.Entities.Awards
{
    [Table("BS__EMS_OPTION_GRANT")]
    public partial class BS__EMS_OPTION_GRANT
    {
        public BS__EMS_OPTION_GRANT()
        {
            EMS_OPTION_FAIR_VALUE_DETAILS = new HashSet<EMS_OPTION_FAIR_VALUE_DETAILS>();
            EMS_FVO_FROM_AWARDS_FILE = new HashSet<EMS_FVO_FROM_AWARDS_FILE>();
            EMS_ISO_DD = new HashSet<EMS_ISO_DD>();
            EMS_OPTION_CANCELLATION = new HashSet<EMS_OPTION_CANCELLATION>();
            EMS_OPT_EXP_OVR = new HashSet<EMS_OPT_EXP_OVR>();
            EMS_OPTION_GRANT_PARAMETER = new HashSet<EMS_OPTION_GRANT_PARAMETER>();
            BS__EMS_STOCK_OPTION_EXERCISE = new HashSet<BS__EMS_STOCK_OPTION_EXERCISE>();
            EMS_OPTION_TRANSFER = new HashSet<EMS_OPTION_TRANSFER>();
            BS__EMS_SAR = new HashSet<BS__EMS_SAR>();
            EMS_TRANCHE_ACCELERATION = new HashSet<EMS_TRANCHE_ACCELERATION>();
            EMS_GRANT_DOCUMENT = new HashSet<EMS_GRANT_DOCUMENT>();
            EMS_OPTION_TERM_ACTION = new HashSet<EMS_OPTION_TERM_ACTION>();
            EMS_OPTION_TERM_PROVISION = new HashSet<EMS_OPTION_TERM_PROVISION>();
            EMS_RS_AWARD_BANKING = new HashSet<EMS_RS_AWARD_BANKING>();
            EMS_OPTION_DTA_BALANCE = new HashSet<EMS_OPTION_DTA_BALANCE>();
            EMS_GRANT_ATTRIBUTE_OPTION_GRANTS = new HashSet<EMS_GRANT_ATTRIBUTE_OPTION_GRANT>();
            EMS_GRANT_TRANSFERS_OPTIONS = new HashSet<EMS_GRANT_TRANSFER>();
            EMS_GRANT_MOBILITY_TAXATION = new HashSet<EMS_GRANT_MOBILITY_TAXATION>();
        }

        public decimal? COMPANYID { get; set; }

        public decimal? STOCKOPTIONPLANID { get; set; }

        [Required]
        [StringLength(5)]
        public string OPTIONTYPECODE { get; set; }

        [Key]
        public decimal GRANTID { get; set; }

        public decimal? VESTINGSCHEDULEID { get; set; }

        public DateTime? GRANTDATE { get; set; }

        public decimal? VARIABLEOPTIONSCHEDID { get; set; }

        public DateTime? VESTINGSTARTDATE { get; set; }

        public decimal? SHARESGRANTED { get; set; }

        public DateTime? EXPIRATIONDATE { get; set; }

        public decimal? PRICINGTERM { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [Required]
        [StringLength(1)]
        public string STATUS { get; set; }

        public decimal? SHARESFORFEITEDX { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? SHARESEXPIREDX { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? TERMCAUSEEXPDAYS { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        public decimal? TERMVOLUNTARYEXPDAYS { get; set; }

        public decimal? TERMINVOLUNTARYEXPDAYS { get; set; }

        public decimal? TERMDEATHEXPDAYS { get; set; }

        public decimal? TERMDISABILITYEXPDAYS { get; set; }

        public decimal? TERMRETIREMENTEXPDAYS { get; set; }

        [StringLength(1)]
        public string ALLOWEARLYEXERCISE { get; set; }

        [StringLength(1)]
        public string REQUIREEXERCISEAPPROVAL { get; set; }

        public DateTime? SHARESEXPIREDUPDATEDDATE { get; set; }

        public DateTime? FORFEITUREDATE { get; set; }

        public DateTime? SHARESEXPIREDDATE { get; set; }

        public decimal? VESTINGYEARS { get; set; }

        public decimal? VESTINGTEMPLATEID { get; set; }

        public decimal? REPRICEGRANTID { get; set; }

        [StringLength(1)]
        public string ACCOUNTINGMETHODCODE { get; set; }

        public DateTime? REPRICEDATE { get; set; }

        [StringLength(1)]
        public string REPRICEEXPENSETERMINATION { get; set; }

        [StringLength(1)]
        public string DISQUALIFIEDISO { get; set; }

        public decimal? TERMCAUSEEXPMOS { get; set; }

        public decimal? TERMVOLUNTARYEXPMOS { get; set; }

        public decimal? TERMINVOLUNTARYEXPMOS { get; set; }

        public decimal? TERMDEATHEXPMOS { get; set; }

        public decimal? TERMDISABILITYEXPMOS { get; set; }

        public decimal? TERMRETIREMENTEXPMOS { get; set; }

        public decimal? RISKFREEINTERESTRATE { get; set; }

        public DateTime? VESTINGSTOPDATE { get; set; }

        public decimal? EQUITYHOLDERID { get; set; }

        public decimal? GRANTPRICE { get; set; }
        public decimal? GRANTPRICEINPUT { get; set; }
        public decimal? EXCHANGERATE { get; set; }

        [StringLength(3)]
        public string GRANTPRICEINPUTCURRENCY { get; set; }

        [ForeignKey(nameof(TaxGroup))]
        public decimal? TAXGROUPLOOKUPID { get; set; }

        [Required]
        [StringLength(25)]
        public string GRANTNUMBER { get; set; }

        public DateTime? CREATEDATE { get; set; }

        [StringLength(1)]
        public string GRANTLIFEMODEL { get; set; }

        public decimal? FORFEITURERATE { get; set; }

        public decimal? MARKETPRICEATAWARD { get; set; }

        [StringLength(1)]
        public string DEFERTOGRANTEXP { get; set; }

        public DateTime? FORFEITUREENTRYDATEX { get; set; }

        public DateTime? EXPIRATIONENTRYDATEX { get; set; }

        public DateTime? MATERIALMODIFICATIONDATE { get; set; }

        public DateTime? DELETEDATE { get; set; }

        [StringLength(250)]
        public string GRANTCOMMENT { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        public decimal? ISO422ID { get; set; }

        public string EXCLUDEFROMISOSPLIT { get; set; }

        public DateTime? ACKNOWLEDGEMENTDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string ISOEXERCISETAXEDASNQSOFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string ACCELERATEVESTOVERRIDE { get; set; }

        public decimal? ACCELERATEVESTADDITIONALYEARS { get; set; }

        public DateTime? RETELIGIBILITYDATE { get; set; }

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

        public decimal? FAIRVALUEATMOD { get; set; }

        public decimal? SHARESOUTSTANDINGATMOD { get; set; }

        [StringLength(5)]
        public string ORIGINALOPTIONTYPECODE { get; set; }

        public decimal? ORIGINALSHARESGRANTED { get; set; }

        public decimal? ORIGINALGRANTPRICE { get; set; }

        public DateTime? SYSENTRYDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string SHOWPENDINGONPARTICIPANTPORTAL { get; set; }

        public decimal? PERFSCHEDULEID { get; set; }

        [StringLength(1)]
        public string POSTADOPTEXPALLOC { get; set; }

        public DateTime? DATEPERFORMANCEFACTORAPPLIED { get; set; }

        public decimal PERFTREATMENTTYPEID { get; set; }

        [StringLength(1)]
        public string TREATASPERFAWARD { get; set; }

        [StringLength(1)]
        public string EXPENSINGSTARTDATEFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string RETURNEXERCISESTOBROKERFLAG { get; set; }

        [StringLength(10)]
        public string STRAIGHTLINEMETHOD { get; set; }

        public DateTime? GRANTACTIONACCEPTBYDATE { get; set; }
        public long? RULEUID { get; set; }
        public DateTime? RULEUIDLASTMODDATETIME { get; set; }

        [StringLength(1)]
        public string FORFEITUREMETHOD { get; set; }

        [StringLength(1)]
        public string CUSTOMEXPENSINGDATEFLAG { get; set; }

        [StringLength(1)]
        public string DONOTEXPENSE { get; set; }

        public string MOBILITYENABLED { get; set; }
        public int MOBILITYSETTING { get; set; }

        [StringLength(1)]
        public string ISTRANSFEREDGRANT { get; set; }

        public string MERGINGANDACQUISATIONENABLED { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY { get; set; }

        public virtual ICollection<EMS_OPTION_FAIR_VALUE_DETAILS> EMS_OPTION_FAIR_VALUE_DETAILS { get; set; }

        public virtual ICollection<EMS_FVO_FROM_AWARDS_FILE> EMS_FVO_FROM_AWARDS_FILE { get; set; }

        public virtual BS__EMS_STOCK_OPTION_PLAN BS__EMS_STOCK_OPTION_PLAN { get; set; }

        public virtual ICollection<EMS_ISO_DD> EMS_ISO_DD { get; set; }

        public virtual ICollection<EMS_OPTION_CANCELLATION> EMS_OPTION_CANCELLATION { get; set; }

        public virtual ICollection<EMS_OPT_EXP_OVR> EMS_OPT_EXP_OVR { get; set; }

        public virtual ICollection<EMS_OPTION_GRANT_PARAMETER> EMS_OPTION_GRANT_PARAMETER { get; set; }

        public virtual ICollection<BS__EMS_STOCK_OPTION_EXERCISE> BS__EMS_STOCK_OPTION_EXERCISE { get; set; }

        public virtual EMS_EQUITYHOLDER EMS_EQUITYHOLDER { get; set; }

        public virtual ICollection<EMS_OPTION_TRANSFER> EMS_OPTION_TRANSFER { get; set; }

        public virtual ICollection<BS__EMS_SAR> BS__EMS_SAR { get; set; }

        public virtual ICollection<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATION { get; set; }

        public virtual ICollection<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENT { get; set; }

        public virtual ICollection<EMS_OPTION_TERM_ACTION> EMS_OPTION_TERM_ACTION { get; set; }

        public virtual ICollection<EMS_OPTION_TERM_PROVISION> EMS_OPTION_TERM_PROVISION { get; set; }

        public virtual ICollection<EMS_RS_AWARD_BANKING> EMS_RS_AWARD_BANKING { get; set; }

        public virtual ICollection<EMS_OPTION_DTA_BALANCE> EMS_OPTION_DTA_BALANCE { get; set; }
        public virtual ICollection<EMS_GRANT_ATTRIBUTE_OPTION_GRANT> EMS_GRANT_ATTRIBUTE_OPTION_GRANTS { get; set; }
        public virtual ICollection<EMS_OPT_TERM_OVR> EMS_OPT_TERM_OVRS { get; set; } = new HashSet<EMS_OPT_TERM_OVR>();
        public virtual ICollection<EMS_OPT_TERM_RVS> EMS_OPT_TERM_RVS { get; set; } = new HashSet<EMS_OPT_TERM_RVS>();
        public virtual BS__EMS_COMPANY_RULE BS__EMS_COMPANY_RULE { get; set; }

        [ForeignKey(nameof(GRANTPACKAGECODEID))]
        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE { get; set; }
        public virtual BS__LOOKUP_VALUE TaxGroup { get; set; }
        public virtual ICollection<EMS_GRANT_TRANSFER> EMS_GRANT_TRANSFERS_OPTIONS { get; set; }
        public virtual ICollection<EMS_GRANT_MOBILITY_TAXATION> EMS_GRANT_MOBILITY_TAXATION { get; set; }
    }
}
