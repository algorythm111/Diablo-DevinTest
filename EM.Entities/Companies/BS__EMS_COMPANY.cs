using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EM.BusinessLogic.Companies.Enums;
using EM.Entities.Accounting;
using EM.Entities.Analytics;
using EM.Entities.Awards;
using EM.Entities.BatchStatus;
using EM.Entities.Brokers;
using EM.Entities.CompanyContacts;
using EM.Entities.Connectors;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Features;
using EM.Entities.GrantAttribute;
using EM.Entities.Lookups;
using EM.Entities.Management;
using EM.Entities.Menus;
using EM.Entities.Plans;
using EM.Entities.Reports;
using EM.Entities.Section16;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.Termination;
using EM.Entities.TransactionAttribute;
using EM.Entities.Users;
using EM.Entities.Workflow;

namespace EM.Entities.Companies
{
    /// <summary>
    /// List of all companies in the Certent system.
    /// </summary>
    [Table("BS__EMS_COMPANY")]
    public partial class BS__EMS_COMPANY
    {
        public BS__EMS_COMPANY()
        {
            BS__COMPANY_LOOKUP_CATEGORY = new HashSet<BS__COMPANY_LOOKUP_CATEGORY>();
            BS__EMS_OPTION_GRANT = new HashSet<BS__EMS_OPTION_GRANT>();
            BS__EMS_ROLE_MENU_ITEM = new HashSet<BS__EMS_ROLE_MENU_ITEM>();
            BS__EMS_SECURITY_ISSUE = new HashSet<BS__EMS_SECURITY_ISSUE>();
            EMS_BROKER_VALIDATION_ERROR = new HashSet<EMS_BROKER_VALIDATION_ERROR>();
            EMS_COMPANY_BROKER = new HashSet<EMS_COMPANY_BROKER>();
            EMS_EQH_COST_SHARING = new HashSet<EMS_EQH_COST_SHARING>();
            //EMS_UDBI_EXERCISE_TAX_UPDATES = new HashSet<EMS_UDBI_EXERCISE_TAX_UPDATES>();
            //EMS_UDBI_RELEASES_TAX_UPDATES = new HashSet<EMS_UDBI_RELEASES_TAX_UPDATES>();
            EASIMGT_INVOICE_HEADER = new HashSet<EASIMGT_INVOICE_HEADER>();
            EASIMGT_COMPANY_PRODUCT = new HashSet<EASIMGT_COMPANY_PRODUCT>();
            EMS_AUTOEX_COMPANY_FILTER = new HashSet<EMS_AUTOEX_COMPANY_FILTER>();
            EMS_AUTOEX_COMPANY_LIST = new HashSet<EMS_AUTOEX_COMPANY_LIST>();
            EMS_AUTOEXSVC = new HashSet<EMS_AUTOEXSVC>();
            EMS_AWARD = new HashSet<EMS_AWARD>();
            EMS_AWARD_GRANT_CODE = new HashSet<EMS_AWARD_GRANT_CODE>();
            BS__EMS_COMPANY1 = new HashSet<BS__EMS_COMPANY>();
            EMS_COMPANY_FILE_DATA = new HashSet<EMS_COMPANY_FILE_DATA>();
            BS__LOOKUP_VALUE = new HashSet<BS__LOOKUP_VALUE>();
            BS__EMS_COMPANY11 = new HashSet<BS__EMS_COMPANY>();
            EMS_WORKFLOW_STEP = new HashSet<EMS_WORKFLOW_STEP>();
            EMS_WORKFLOW_NOTIFICATION_LIST = new HashSet<EMS_WORKFLOW_NOTIFICATION_LIST>();
            EMS_WORKFLOW_NOTIFICATION = new HashSet<EMS_WORKFLOW_NOTIFICATION>();
            EMS_WORKFLOW_ITEM = new HashSet<EMS_WORKFLOW_ITEM>();
            EMS_WORKFLOW_QUEUE = new HashSet<EMS_WORKFLOW_QUEUE>();
            EMS_COMPANY_ENCRYPTIONKEYS = new HashSet<EMS_COMPANY_ENCRYPTIONKEYS>();
            EMS_COMPANY_EXTRACTS = new HashSet<EMS_COMPANY_EXTRACTS>();
            EMS_COMPANY_FILE = new HashSet<EMS_COMPANY_FILE>();
            EMS_COMPANY_SOFT_DELETES = new HashSet<EMS_COMPANY_SOFT_DELETES>();
            EASIMGT_COMPANY_BILLING_EVENT = new HashSet<EASIMGT_COMPANY_BILLING_EVENT>();
            BS__EMS_CONTACT_INFO1 = new HashSet<BS__EMS_CONTACT_INFO>();
            EMS_DEL_SUPPLEMENTAL_OVERRIDES = new HashSet<EMS_DEL_SUPPLEMENTAL_OVERRIDES>();
            EMS_DOCUMENT_IMAGE = new HashSet<EMS_DOCUMENT_IMAGE>();
            EMS_EQUITYHOLDER = new HashSet<EMS_EQUITYHOLDER>();
            //EMS_UDBI_LOCATION_TAX_CODE = new HashSet<EMS_UDBI_LOCATION_TAX_CODE>();
            //BS__EMS_VARIABLE_OPTION_SCHED = new HashSet<BS__EMS_VARIABLE_OPTION_SCHED>();
            //EMS_CE_PERFORMANCE = new HashSet<EMS_CE_PERFORMANCE>();
            EMS_EXPECTED_VEST_FACTOR = new HashSet<EMS_EXPECTED_VEST_FACTOR>();
            EMS_FISCAL_PERIOD = new HashSet<EMS_FISCAL_PERIOD>();
            EMS_FORFEITURE_EXP_PERCENTAGE = new HashSet<EMS_FORFEITURE_EXP_PERCENTAGE>();
            EMS_OPTION_EXPECTED_LIFE = new HashSet<EMS_OPTION_EXPECTED_LIFE>();
            //EMS_PARTICIPANT_DOCUMENT_CNTR = new HashSet<EMS_PARTICIPANT_DOCUMENT_CNTR>();
            EMS_PARTICIPANT_DOCUMENT = new HashSet<EMS_PARTICIPANT_DOCUMENT>();
            EMS_PLAN = new HashSet<EMS_PLAN>();
            EMS_PRICE_FEED_ERROR_LOG = new HashSet<EMS_PRICE_FEED_ERROR_LOG>();
            //EMS_REPORT = new HashSet<EMS_REPORT>();
            EMS_REPORT_COMPANY = new HashSet<EMS_REPORT_COMPANY>();
            EMS_REPORT_SELECTION_SETTINGS = new HashSet<EMS_REPORT_SELECTION_SETTINGS>();
            EMS_REPORT_BATCH = new HashSet<EMS_REPORT_BATCH>();
            EMS_RS_AWARD = new HashSet<EMS_RS_AWARD>();
            EMS_SCHEDULE = new HashSet<EMS_SCHEDULE>();
            BS__EMS_SECURITIES = new HashSet<BS__EMS_SECURITIES>();
            //EMS_SPECIAL_HANDLING = new HashSet<EMS_SPECIAL_HANDLING>();
            EMS_SSO_COMMUNITY_USER = new HashSet<EMS_SSO_COMMUNITY_USER>();
            EMS_SSO_MAP = new HashSet<EMS_SSO_MAP>();
            //EMS_SUPPLEMENTAL_OVERRIDES = new HashSet<EMS_SUPPLEMENTAL_OVERRIDES>();
            //EMS_TAG_COMPANY_OVERRIDE = new HashSet<EMS_TAG_COMPANY_OVERRIDE>();
            EMS_TAX_ENTITY = new HashSet<EMS_TAX_ENTITY>();
            EMS_TRANCHE_ACCELERATION = new HashSet<EMS_TRANCHE_ACCELERATION>();
            EMS_TRANSACTION = new HashSet<EMS_TRANSACTION>();
            EMS_VENDOR_COMPANY = new HashSet<EMS_VENDOR_COMPANY>();
            BS__EMS_VESTING_SCHEDULE = new HashSet<BS__EMS_VESTING_SCHEDULE>();
            BS__EMS_VESTING_TEMPLATE = new HashSet<BS__EMS_VESTING_TEMPLATE>();
            EMS_WEB_SITE_TIMEOUT = new HashSet<EMS_WEB_SITE_TIMEOUT>();
            EMS_WORKFLOW_EMAIL = new HashSet<EMS_WORKFLOW_EMAIL>();
            ESPP_ELIGIBILITY = new HashSet<ESPP_ELIGIBILITY>();
            ESPP_FORFEITURE_EXP_PERCENTAGE = new HashSet<ESPP_FORFEITURE_EXP_PERCENTAGE>();
            ESPP_YR_CONTRIBS = new HashSet<ESPP_YR_CONTRIBS>();
            //EMS_FIX_ORDER_TRANSFORMATION = new HashSet<EMS_FIX_ORDER_TRANSFORMATION>();
            EMS_COMPANY_AUTH = new HashSet<EMS_COMPANY_AUTH>();
            EMS_GRANT_DOCUMENT = new HashSet<EMS_GRANT_DOCUMENT>();
            EMS_WEB_SITE_HELP = new HashSet<EMS_WEB_SITE_HELP>();
            ESPP_ENROLLMENT_PERIOD = new HashSet<ESPP_ENROLLMENT_PERIOD>();
            EMS_PEER_GROUP_VOL_CALC = new HashSet<EMS_PEER_GROUP_VOL_CALC>();
            EMS_PEER_GROUP_PROFILE = new HashSet<EMS_PEER_GROUP_PROFILE>();
            //S16COMPANY = new HashSet<S16COMPANY>();
            EMS_PERF_SCHEDULE = new HashSet<EMS_PERF_SCHEDULE>();
            //EMS_PARTICIPANT_HOME_PAGE_MSG = new HashSet<EMS_PARTICIPANT_HOME_PAGE_MSG>();
            BS__EMS_COMPANY_ROLE = new HashSet<BS__EMS_COMPANY_ROLE>();
            EMS_SORT_BUCKETS = new HashSet<EMS_SORT_BUCKETS>();
            EMS_COMPANY_BROKER_INTERFACE = new HashSet<EMS_COMPANY_BROKER_INTERFACE>();
            EMS_EQUITYHOLDER_YTD_COMP = new HashSet<EMS_EQUITYHOLDER_YTD_COMP>();
            EMS_TAX_ITEM = new HashSet<EMS_TAX_ITEM>();
            EMS_TAX_ITEM_WITHHOLDING = new HashSet<EMS_TAX_ITEM_WITHHOLDING>();
            EMS_SECTION16_EVENT_LOG = new HashSet<EMS_SECTION16_EVENT_LOG>();
            //EMS_SECURITY_SPLIT_CHECKLIST = new HashSet<EMS_SECURITY_SPLIT_CHECKLIST>();
            EMS_SSO_PROVIDER1 = new HashSet<EMS_SSO_PROVIDER>();
            EMS_CARVE_OUT = new HashSet<EMS_CARVE_OUT>();
            EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE = new HashSet<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE>();
            EMS_TRANSACTION_ATTRIBUTE_RS_EVENT = new HashSet<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT>();
        }

        [Key]
        public decimal COMPANYID { get; set; }

        public decimal? BROKERID { get; set; }

        public decimal? INCORPSTATELOOKUPID { get; set; }

        [StringLength(1)]
        public string PUBLICLYTRADED { get; set; }

        [StringLength(1)]
        public string BLOCKESPPFINANCIALREPORTS { get; set; }

        [StringLength(20)]
        public string TICKERSYMBOL { get; set; }

        public decimal? TRADINGEXCHANGELOOKUPID { get; set; }

        public decimal? FISCALYEAREND { get; set; }

        public decimal? FEDTAXBRACKET { get; set; }

        public decimal? STATETAXBRACKET { get; set; }

        public byte? ACCOUNTINGPERIODS { get; set; }

        public DateTime? REPORTINGBEGOFPERIOD { get; set; }

        public DateTime? REPORTINGENDOFPERIOD { get; set; }

        public decimal? PRIMARYCONTACTID { get; set; }

        [StringLength(50)]
        public string PRESIDENT { get; set; }

        public DateTime? LASTMODDATETIME { get; set; }

        [StringLength(50)]
        public string SECRETARY { get; set; }

        [StringLength(1)]
        public string OWNERSHIPPCTCALCMETHOD { get; set; }

        public decimal? LASTMODROLEID { get; set; }

        public decimal? LASTMODCOMPANYFIRMID { get; set; }

        public decimal? LASTMODEMPSALESREPID { get; set; }

        [StringLength(3)]
        public string COUNTRY { get; set; }

        [StringLength(1)]
        public string TREASSTOCKACCTMETHOD { get; set; }

        [StringLength(80)]
        public string COMPANYNAME { get; set; }

        [StringLength(50)]
        public string ADDRESSLINE1 { get; set; }

        [StringLength(50)]
        public string ADDRESSLINE2 { get; set; }

        [StringLength(50)]
        public string CITY { get; set; }

        [StringLength(2)]
        public string STATE { get; set; }

        [StringLength(15)]
        public string ZIPCODE { get; set; }

        [StringLength(15)]
        public string FAX { get; set; }

        [StringLength(15)]
        public string PHONE { get; set; }

        [StringLength(100)]
        public string WEBSITEADDRESS { get; set; }

        [StringLength(9)]
        public string TAXID { get; set; }

        public DateTime? SETUPPERIODENDDATE { get; set; }

        public decimal? TRANSFERAGENTID { get; set; }

        [Required]
        [StringLength(1)]
        public string EMAILACTIVE { get; set; }

        public decimal? FEDSTATUTORYRATE { get; set; }

        public DateTime? SFAS123REFFECTIVEDATE { get; set; }

        [StringLength(1)]
        public string PRE123RFORFEITURETREATMENT { get; set; }

        [StringLength(50)]
        public string CLIENTCOMPANYID { get; set; }

        [StringLength(5)]
        public string TRANSITIONMETHOD { get; set; }

        [StringLength(1)]
        public string APICCALCMETHOD { get; set; }

        [Required]
        [StringLength(1)]
        public string USEHYPERBOLICFORFCALC { get; set; }

        [StringLength(1)]
        public string USEFIFO4EXPENSEREVERSAL { get; set; }

        public decimal? LASTMODUSERID { get; set; }

        [StringLength(1)]
        public string EXPENSENETILLSETTLED { get; set; }

        [StringLength(5)]
        public string PREFASEXPVALMETHOD { get; set; }

        [StringLength(10)]
        public string COMPANYTYPES { get; set; }

        public DateTime? CONTRACTSTARTDATE { get; set; }

        [StringLength(20)]
        public string FTPPASSWORD { get; set; }

        public DateTime? DATAUPLOADDATE { get; set; }

        public DateTime? SFASLASTMODDATETIME { get; set; }

        public decimal? SFASLASTMODUSERID { get; set; }

        [StringLength(50)]
        public string EXTERNALUSERFILENAME { get; set; }

        [StringLength(1)]
        public string AUTO422ADJ { get; set; }

        [StringLength(1)]
        public string ENABLEISOSPLITJOB { get; set; }

        public decimal? DEFAULTEPFPERCENTAGE { get; set; }

        public decimal COMPANYTYPEID { get; set; }

        [StringLength(1)]
        public string STATUS { get; set; }

        public DateTime? DATESTATUSCHANGED { get; set; }

        public decimal? COMPANYSALESREPID { get; set; }

        public decimal? RENEWALCYCLE { get; set; }

        public decimal? BILLINGCYCLE { get; set; }

        public DateTime? NEXTRENEWALDATE { get; set; }

        [StringLength(1)]
        public string FASONLY { get; set; }

        public decimal? DEFAULTROLE { get; set; }

        public decimal? DEFAULTSECURITYLEVEL { get; set; }

        public decimal? CHANNELPARTNERID { get; set; }

        [StringLength(1)]
        public string BILLCHANNELPARTNER { get; set; }

        [StringLength(4000)]
        public string EASIMGTNOTES { get; set; }

        public DateTime? CREATEDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string BLOCKSAACCESS { get; set; }

        [Required]
        [StringLength(1)]
        public string ECHOSUBSCRIBER { get; set; }

        [StringLength(12)]
        public string SOPTID { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTICIPANTTAXLOCATIONCODE { get; set; }

        [Required]
        [StringLength(1)]
        public string PEERGROUPVOLATILITYENABLEDFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string EXERDATENONSALEMKTCLOSEDRULE { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWSDSFIXELECTEDMKTCLOSED { get; set; }

        public decimal MINIMUMSALEEXERCISESPREAD { get; set; }

        public decimal MINIMUMNONSALEEXERCISESPREAD { get; set; }

        public decimal MINIMUMSALEPROCEEDS { get; set; }

        public decimal? COMPANYDEDICATEDFIXBROKER { get; set; }

        public DateTime? COMPANYTRANSATTESTATIONDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string SOARELREQSETTLEMENTSALE { get; set; }

        [Required]
        [StringLength(1)]
        public string SOARELREQSETTLEMENTNONSALE { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWFIXAUTOEXECWHENAPPRREQ { get; set; }

        public DateTime? COSTSHARINGADOPTIONDATE { get; set; }

        [StringLength(1)]
        public string USEENTIRETAXBENEFITINCEDLTN { get; set; }

        public byte[] COMPANYLOGO { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTICIPANTTRANSACTIONSENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTICIPANTAIAPENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string PARTICIPANTLTIPENABLED { get; set; }

        [Required]
        [StringLength(1)]
        public string UDBIFLAG { get; set; }

        [StringLength(1)]
        public string IGNOREIFRSTAXBENEFIT { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWSTCFIX { get; set; }

        [Required]
        [StringLength(1)]
        public string USESALEPRICEONPROXYREPORTS { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWPASSWORDRESETONPPTPORTAL { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWONLINEAUTHENTICATION { get; set; }

        [Required]
        [StringLength(1)]
        public string ALLOWMULTICURRENCY { get; set; }

        [Required]
        public ExchangeRateBasis EXCHANGERATEBASIS { get; set; }

        [StringLength(1)]
        public string INCLUDEDEU { get; set; }

        public decimal? DEUPRECISION { get; set; }

        [Required]
        [StringLength(1)]
        public string DBIAUTOMATICAPPROVALFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string DBISAAUTOMATICAPPROVALFLAG { get; set; }

        [StringLength(1)]
        public string RETURNFORFCREDITAFTERSPO { get; set; }

        [Required]
        [StringLength(1)]
        public string DTAREVERSALTAXRATEASOF { get; set; }

        [Required]
        [StringLength(1)]
        public string ENABLEPARTIALDEFERRALS { get; set; }

        [StringLength(1)]
        public string SECTION16FILERFLAG { get; set; }

        public DateTime? SECTION16ACTIVATIONDATE { get; set; }

        [Required]
        [StringLength(1)]
        public string SENDRSRELEASESTOBROKERFLAG { get; set; }

        public decimal ALLOW_ESPP_FVO { get; set; }

        [Required]
        [StringLength(1)]
        public string CAPTABLEANALYTICSFLAG { get; set; }

        [Required]
        public decimal EXERCISEPRECISION { get; set; }

        [StringLength(1)]
        public string USETAXID4EQHCODE { get; set; }

        [StringLength(1)]
        public string USEBANKINGFORINCREMENTAL { get; set; }

        [StringLength(1)]
        public string SHOWCHAT { get; set; }

        public DateTime? ASU201609ADOPTIONDATE { get; set; }
        public DateTime? ASU201807ADOPTIONDATE { get; set; }

        [StringLength(1)]
        public string INTRINSICVAL4LIABAWARDS { get; set; }

        [StringLength(1)]
        public string ONTERMINATIONDISABLESSO { get; set; }

        [StringLength(1)]
        public string USEALTERNATEOUTSTANDINGTRANSFERS { get; set; }

        public string REPORTPARAMETERSONCSV { get; set; }

        [StringLength(1)]
        public string SHOWPARAMETERSONREPORTS { get; set; }

        [StringLength(1)]
        public string ENABLERESIDUALCARRYFORWARD { get; set; } //Y/N


        [Required]
        [StringLength(1)]
        public string HIDEPARTICIPANTID { get; set; }

        [StringLength(1)]
        public string SETFMVWITHDBJOB { get; set; }

        [StringLength(1)]
        public string OVERRIDEEXPIREFTPPASSWORD { get; set; }

        [Required]
        [StringLength(1)]
        public string DISPLAYBROKERACCOUNT { get; set; }

        [Required]
        [StringLength(1)]
        public string ESPPRELEASEDATELABELFLAG { get; set; }

        [Required]
        [StringLength(1)]
        public string COMPLEVELGRANTNUMGENFLAG { get; set; }
                
        public decimal? PARTICIPANTATTRIBUTEID { get; set; }


        public BS__EMS_COMPANY_GRANT_NEXT_NUM BS__EMS_COMPANY_GRANT_NEXT_NUM { get; set; }

        public virtual ICollection<BS__COMPANY_LOOKUP_CATEGORY> BS__COMPANY_LOOKUP_CATEGORY { get; set; }

        public virtual EMS_BROKER EMS_BROKER { get; set; }

        public virtual ICollection<BS__EMS_OPTION_GRANT> BS__EMS_OPTION_GRANT { get; set; }

        public virtual ICollection<BS__EMS_ROLE_MENU_ITEM> BS__EMS_ROLE_MENU_ITEM { get; set; }

        public virtual ICollection<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUE { get; set; }

        public virtual ICollection<EMS_BROKER_VALIDATION_ERROR> EMS_BROKER_VALIDATION_ERROR { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER> EMS_COMPANY_BROKER { get; set; }

        public virtual ICollection<EMS_EQH_COST_SHARING> EMS_EQH_COST_SHARING { get; set; }

        //public virtual ICollection<EMS_UDBI_EXERCISE_TAX_UPDATES> EMS_UDBI_EXERCISE_TAX_UPDATES { get; set; }

        //public virtual ICollection<EMS_UDBI_RELEASES_TAX_UPDATES> EMS_UDBI_RELEASES_TAX_UPDATES { get; set; }

        public virtual ICollection<EASIMGT_INVOICE_HEADER> EASIMGT_INVOICE_HEADER { get; set; }

        public virtual ICollection<EASIMGT_COMPANY_PRODUCT> EASIMGT_COMPANY_PRODUCT { get; set; }

        public virtual EMS_AUTOEX_COMPANY_CONFIG EMS_AUTOEX_COMPANY_CONFIG { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_FILTER> EMS_AUTOEX_COMPANY_FILTER { get; set; }

        public virtual ICollection<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LIST { get; set; }

        public virtual ICollection<EMS_AUTOEXSVC> EMS_AUTOEXSVC { get; set; }

        public virtual ICollection<EMS_AWARD> EMS_AWARD { get; set; }

        public virtual ICollection<EMS_AWARD_GRANT_CODE> EMS_AWARD_GRANT_CODE { get; set; }

        public virtual EMS_COMPANY_PRICE_FEED_CONFIG EMS_COMPANY_PRICE_FEED_CONFIG { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY1 { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY2 { get; set; }

        public virtual ICollection<EMS_COMPANY_FILE_DATA> EMS_COMPANY_FILE_DATA { get; set; }

        public virtual EASIMGT_COMPANY_SALESREP EASIMGT_COMPANY_SALESREP { get; set; }

        public virtual EASIMGT_COMPANY_TYPE EASIMGT_COMPANY_TYPE { get; set; }

        public virtual ICollection<BS__LOOKUP_VALUE> BS__LOOKUP_VALUE { get; set; }

        public virtual ICollection<BS__EMS_COMPANY> BS__EMS_COMPANY11 { get; set; }

        public virtual BS__EMS_COMPANY BS__EMS_COMPANY3 { get; set; }

        public virtual ICollection<EMS_WORKFLOW_STEP> EMS_WORKFLOW_STEP { get; set; }

        public virtual ICollection<EMS_WORKFLOW_NOTIFICATION_LIST> EMS_WORKFLOW_NOTIFICATION_LIST { get; set; }

        public virtual ICollection<EMS_WORKFLOW_NOTIFICATION> EMS_WORKFLOW_NOTIFICATION { get; set; }

        public virtual ICollection<EMS_WORKFLOW_ITEM> EMS_WORKFLOW_ITEM { get; set; }

        public virtual ICollection<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUE { get; set; }

        public virtual EMS_COMPANY_CLONED EMS_COMPANY_CLONED { get; set; }

        public virtual ICollection<EMS_COMPANY_ENCRYPTIONKEYS> EMS_COMPANY_ENCRYPTIONKEYS { get; set; }

        public virtual ICollection<EMS_COMPANY_EXTRACTS> EMS_COMPANY_EXTRACTS { get; set; }

        public virtual ICollection<EMS_COMPANY_FILE> EMS_COMPANY_FILE { get; set; }

        public virtual ICollection<EMS_COMPANY_SOFT_DELETES> EMS_COMPANY_SOFT_DELETES { get; set; }

        public virtual ICollection<EASIMGT_COMPANY_BILLING_EVENT> EASIMGT_COMPANY_BILLING_EVENT { get; set; }

        public virtual BS__EMS_CONTACT_INFO BS__EMS_CONTACT_INFO { get; set; }

        public virtual ICollection<BS__EMS_CONTACT_INFO> BS__EMS_CONTACT_INFO1 { get; set; }

        public virtual ICollection<EMS_DEL_SUPPLEMENTAL_OVERRIDES> EMS_DEL_SUPPLEMENTAL_OVERRIDES { get; set; }

        public virtual ICollection<EMS_DOCUMENT_IMAGE> EMS_DOCUMENT_IMAGE { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER> EMS_EQUITYHOLDER { get; set; }

        //public virtual ICollection<EMS_UDBI_LOCATION_TAX_CODE> EMS_UDBI_LOCATION_TAX_CODE { get; set; }

        //public virtual ICollection<BS__EMS_VARIABLE_OPTION_SCHED> BS__EMS_VARIABLE_OPTION_SCHED { get; set; }

        //public virtual ICollection<EMS_CE_PERFORMANCE> EMS_CE_PERFORMANCE { get; set; }

        public virtual ICollection<EMS_EXPECTED_VEST_FACTOR> EMS_EXPECTED_VEST_FACTOR { get; set; }

        public virtual ICollection<EMS_FISCAL_PERIOD> EMS_FISCAL_PERIOD { get; set; }

        public virtual ICollection<EMS_FORFEITURE_EXP_PERCENTAGE> EMS_FORFEITURE_EXP_PERCENTAGE { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE1 { get; set; }

        public virtual ICollection<EMS_OPTION_EXPECTED_LIFE> EMS_OPTION_EXPECTED_LIFE { get; set; }

        //public virtual ICollection<EMS_PARTICIPANT_DOCUMENT_CNTR> EMS_PARTICIPANT_DOCUMENT_CNTR { get; set; }

        public virtual ICollection<EMS_PARTICIPANT_DOCUMENT> EMS_PARTICIPANT_DOCUMENT { get; set; }

        public virtual ICollection<EMS_PLAN> EMS_PLAN { get; set; }

        public virtual ICollection<EMS_PRICE_FEED_ERROR_LOG> EMS_PRICE_FEED_ERROR_LOG { get; set; }

        //public virtual ICollection<EMS_REPORT> EMS_REPORT { get; set; }

        public virtual ICollection<EMS_REPORT_COMPANY> EMS_REPORT_COMPANY { get; set; }

        public virtual ICollection<EMS_REPORT_SELECTION_SETTINGS> EMS_REPORT_SELECTION_SETTINGS { get; set; }

        public virtual ICollection<EMS_REPORT_BATCH> EMS_REPORT_BATCH { get; set; }

        public virtual ICollection<EMS_RS_AWARD> EMS_RS_AWARD { get; set; }

        public virtual ICollection<EMS_SCHEDULE> EMS_SCHEDULE { get; set; }

        public virtual ICollection<BS__EMS_SECURITIES> BS__EMS_SECURITIES { get; set; }

        //public virtual ICollection<EMS_SPECIAL_HANDLING> EMS_SPECIAL_HANDLING { get; set; }

        public virtual ICollection<EMS_SSO_COMMUNITY_USER> EMS_SSO_COMMUNITY_USER { get; set; }

        public virtual ICollection<EMS_SSO_MAP> EMS_SSO_MAP { get; set; }

        public virtual EMS_SSO_PROVIDER EMS_SSO_PROVIDER { get; set; }

        //public virtual ICollection<EMS_SUPPLEMENTAL_OVERRIDES> EMS_SUPPLEMENTAL_OVERRIDES { get; set; }

        //public virtual ICollection<EMS_TAG_COMPANY_OVERRIDE> EMS_TAG_COMPANY_OVERRIDE { get; set; }

        public virtual ICollection<EMS_TAX_ENTITY> EMS_TAX_ENTITY { get; set; }

        public virtual BS__LOOKUP_VALUE BS__LOOKUP_VALUE2 { get; set; }

        public virtual ICollection<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATION { get; set; }

        public virtual ICollection<EMS_TRANSACTION> EMS_TRANSACTION { get; set; }

        public virtual ICollection<EMS_VENDOR_COMPANY> EMS_VENDOR_COMPANY { get; set; }

        public virtual ICollection<BS__EMS_VESTING_SCHEDULE> BS__EMS_VESTING_SCHEDULE { get; set; }

        public virtual ICollection<BS__EMS_VESTING_TEMPLATE> BS__EMS_VESTING_TEMPLATE { get; set; }

        public virtual ICollection<EMS_WEB_SITE_TIMEOUT> EMS_WEB_SITE_TIMEOUT { get; set; }

        public virtual ICollection<EMS_WORKFLOW_EMAIL> EMS_WORKFLOW_EMAIL { get; set; }

        public virtual ICollection<ESPP_ELIGIBILITY> ESPP_ELIGIBILITY { get; set; }

        public virtual ICollection<ESPP_FORFEITURE_EXP_PERCENTAGE> ESPP_FORFEITURE_EXP_PERCENTAGE { get; set; }

        public virtual ICollection<ESPP_YR_CONTRIBS> ESPP_YR_CONTRIBS { get; set; }

        //public virtual ICollection<EMS_FIX_ORDER_TRANSFORMATION> EMS_FIX_ORDER_TRANSFORMATION { get; set; }

        public virtual ICollection<EMS_COMPANY_AUTH> EMS_COMPANY_AUTH { get; set; }

        public virtual ICollection<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENT { get; set; }

        public virtual ICollection<EMS_WEB_SITE_HELP> EMS_WEB_SITE_HELP { get; set; }

        public virtual ICollection<ESPP_ENROLLMENT_PERIOD> ESPP_ENROLLMENT_PERIOD { get; set; }

        public virtual ICollection<EMS_PEER_GROUP_VOL_CALC> EMS_PEER_GROUP_VOL_CALC { get; set; }

        public virtual ICollection<EMS_PEER_GROUP_PROFILE> EMS_PEER_GROUP_PROFILE { get; set; }

        //public virtual ICollection<S16COMPANY> S16COMPANY { get; set; }

        public virtual EMS_COMPANY_NOTIFICATION EMS_COMPANY_NOTIFICATION { get; set; }

        public virtual ICollection<EMS_PERF_SCHEDULE> EMS_PERF_SCHEDULE { get; set; }

        //public virtual ICollection<EMS_PARTICIPANT_HOME_PAGE_MSG> EMS_PARTICIPANT_HOME_PAGE_MSG { get; set; }

        public virtual ICollection<BS__EMS_COMPANY_ROLE> BS__EMS_COMPANY_ROLE { get; set; }

        public virtual EMS_BROKER_INTERFACE_LIST EMS_BROKER_INTERFACE_LIST { get; set; }

        public virtual ICollection<EMS_SORT_BUCKETS> EMS_SORT_BUCKETS { get; set; }

        public virtual ICollection<EMS_COMPANY_BROKER_INTERFACE> EMS_COMPANY_BROKER_INTERFACE { get; set; }

        public virtual EMS_COMPANY_EXTENDED EMS_COMPANY_EXTENDED { get; set; }

        public virtual ICollection<EMS_EQUITYHOLDER_YTD_COMP> EMS_EQUITYHOLDER_YTD_COMP { get; set; }

        public virtual BS__EMS_STOCK_OPT_EXER_NXT_NUM BS__EMS_STOCK_OPT_EXER_NXT_NUM { get; set; }

        public virtual EMS_ORDER_NEXT_NUM EMS_ORDER_NEXT_NUM { get; set; }

        public virtual ICollection<EMS_TAX_ITEM> EMS_TAX_ITEM { get; set; }

        public virtual ICollection<EMS_TAX_ITEM_WITHHOLDING> EMS_TAX_ITEM_WITHHOLDING { get; set; }

        public virtual ICollection<EMS_SECTION16_EVENT_LOG> EMS_SECTION16_EVENT_LOG { get; set; }

        //public virtual ICollection<EMS_SECURITY_SPLIT_CHECKLIST> EMS_SECURITY_SPLIT_CHECKLIST { get; set; }

        public virtual ICollection<EMS_SSO_PROVIDER> EMS_SSO_PROVIDER1 { get; set; }

        public virtual ESPP_NOTIFICATION_PREFERENCE ESPP_NOTIFICATION_PREFERENCE { get; set; }
        public virtual ICollection<COMPANY_CONTACT> COMPANY_CONTACTS { get; set; }
        public virtual ICollection<EMS_CARVE_OUT> EMS_CARVE_OUT { get; set; }
        public virtual ICollection<EMS_COMPANY_CURRENCY> EMS_COMPANY_CURRENCIES { get; set; }
        public virtual ICollection<EMS_FEATURE_COMPANY> EMS_FEATURE_COMPANY { get; set; }
        public virtual ICollection<BS__EMS_COMPANY_RULE> BS__EMS_COMPANY_RULE { get; set; }
        public virtual ICollection<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }
        public virtual ICollection<EMS_GLOBAL_CACHE> EMS_GLOBAL_CACHE { get; set; }

        [InverseProperty(nameof(EMS_TERM_RULE.BS__EMS_COMPANY))]
        public virtual ICollection<EMS_TERM_RULE> TerminationRules { get; set; } = new HashSet<EMS_TERM_RULE>();
        public virtual ICollection<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE> EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE { get; set; }
        public virtual ICollection<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT> EMS_TRANSACTION_ATTRIBUTE_RS_EVENT { get; set; }


        [InverseProperty(nameof(EMS_GRANT_ATTRIBUTE.BS__EMS_COMPANY))]
        public virtual ICollection<EMS_GRANT_ATTRIBUTE> EMS_GRANT_ATTRIBUTES { get; set; } = new HashSet<EMS_GRANT_ATTRIBUTE>();

        [InverseProperty(nameof(EMS_EQUITYHOLDER_ATTRIBUTE.BS__EMS_COMPANY))]
        public virtual ICollection<EMS_EQUITYHOLDER_ATTRIBUTE> EMS_EQUITYHOLDER_ATTRIBUTES { get; set; } = new HashSet<EMS_EQUITYHOLDER_ATTRIBUTE>();
    }
}
