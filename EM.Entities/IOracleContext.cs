using EM.Entities.Accounting;
using EM.Entities.Audits;
using EM.Entities.Awards;
using EM.Entities.Brokers;
using EM.Entities.Communications;
using EM.Entities.Companies;
using EM.Entities.Connectors;
using EM.Entities.Documents;
using EM.Entities.Equityholders;
using EM.Entities.ESPP;
using EM.Entities.Exercises;
using EM.Entities.Features;
using EM.Entities.Home;
using EM.Entities.Importer;
using EM.Entities.Integrations;
using EM.Entities.LongShares;
using EM.Entities.Lookups;
using EM.Entities.Management;
using EM.Entities.Menus;
using EM.Entities.Metrics;
using EM.Entities.Notifications;
using EM.Entities.PartnerIntegration;
using EM.Entities.Plans;
using EM.Entities.Reports;
using EM.Entities.SchemaProperties;
using EM.Entities.Section16;
using EM.Entities.Securities;
using EM.Entities.Taxes;
using EM.Entities.TokenStore;
using EM.Entities.Users;
using EM.Entities.Views;
using EM.Entities.Workflow;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Threading;
using System.Threading.Tasks;
using EM.Entities.CompanyContacts;
using System.Collections.Generic;
using EM.Entities.Preclearance;
using System.Data;
using EM.Entities.Analytics;
using EM.Entities.InvestorView;
using EM.Entities.Migrations;

namespace EM.Entities
{
    /// <summary>
    /// If you add anything here, make sure to update OracleContext.cs
    /// </summary>
    public interface IOracleContext
    {

        void SetSession(int sessionId, int companyId, int userId, int roleId, string ipAddress);

        #region Common
        DbSet<EMS_FISCAL_PERIOD> EMS_FISCAL_PERIOD { get; set; }
        DbSet<EMS_VOLATILITY_RATE> EMS_VOLATILITY_RATES { get; set; }
        DbSet<BS__EMS_VOLATILITY> BS__EMS_VOLATILITY { get; set; }
        DbSet<EMS_CE_PERFORMANCE> EMS_CE_PERFORMANCES { get; set; }
        DbSet<BS__EMS_USER> BS__EMS_USERS { get; set; }
        DbSet<BS__EMS_ROLE> BS__EMS_ROLES { get; set; }
        DbSet<BS__EMS_USER_ROLE> BS__EMS_USER_ROLES { get; set; }
        DbSet<BS__EMS_WEB_SITE_SESSION> BS__EMS_WEB_SITE_SESSIONS { get; set; }
        DbSet<BS__EMS_USER_SECURITY_LEVEL> BS__EMS_USER_SECURITY_LEVELS { get; set; }
        DbSet<BS__EMS_CONTACT_INFO> BS__EMS_CONTACT_INFO { get; set; }
        DbSet<BS__EMS_WEB_SITE_SESSION_VAR> BS__EMS_WEB_SITE_SESSION_VARS { get; set; }
        DbSet<EMS_WEB_SITE_TIMEOUT> EMS_WEB_SITE_TIMEOUTS { get; set; }
        DbSet<EMS_WEB_SITE_HELP> EMS_WEB_SITE_HELP { get; set; }
        DbSet<EMS_OAUTH_REFRESH_TOKEN> EMS_OAUTH_REFRESH_TOKENS { get; set; }
        DbSet<EMS_SSO_COMMUNITY_USER> EMS_SSO_COMMUNITY_USERS { get; set; }
        DbSet<EMS_SSO_MAP> EMS_SSO_MAPS { get; set; }
        DbSet<EMS_DNS_RESERVED_NAME> EMS_DNS_RESERVED_NAMES { get; set; }
        DbSet<BS__EMS_WEB_SITE_SESSION_DATA> BS__EMS_WEB_SITE_SESSION_DATA { get; set; }
        DbSet<BS__EMS_ROLE_MENU_ITEM> BS__EMS_ROLE_MENU_ITEMS { get; set; }
        DbSet<BS__EMS_MENU_ITEM> BS__EMS_MENU_ITEMS { get; set; }
        DbSet<BS__EMS_MENU_ITEM_SECURITY> BS__EMS_MENU_ITEM_SECURITY { get; set; }
        DbSet<BS__EMS_SECURITY_LEVEL> BS__EMS_SECURITY_LEVELS { get; set; }
        DbSet<EMS_APP_DEPLOYMENT> EMS_APP_DEPLOYMENTS { get; set; }
        DbSet<EMS_SCHEMA_PROPERTY> EMS_SCHEMA_PROPERTIES { get; set; }
        DbSet<EMS_API_ROUTE_SECURITY> EMS_API_ROUTE_SECURITY { get; set; }
        DbSet<EASIMGT_PRODUCT_ITEM> EASIMGT_PRODUCT_ITEMS { get; set; }
        DbSet<EASIMGT_COMPANY_PRODUCT> EASIMGT_COMPANY_PRODUCTS { get; set; }
        DbSet<EASIMGT_BROKER_REP> EASIMGT_BROKER_REPS { get; set; }
        DbSet<EASIMGT_COMPANY_SALESREP> EASIMGT_COMPANY_SALESREPS { get; set; }
        DbSet<EASIMGT_SALESREP_PROD_COMRATE> EASIMGT_SALESREP_PROD_COMRATES { get; set; }
        DbSet<EASIMGT_INVOICE_HEADER> EASIMGT_INVOICE_HEADERS { get; set; }
        DbSet<EASIMGT_INVOICE_DETAIL> EASIMGT_INVOICE_DETAILS { get; set; }
        DbSet<EASIMGT_COMPANY_TYPE> EASIMGT_COMPANY_TYPES { get; set; }
        DbSet<EASIMGT_COMPANY_BILLING_EVENT> EASIMGT_COMPANY_BILLING_EVENTS { get; set; }
        DbSet<EMS_AUTOEXSVC> EMS_AUTOEXSVC { get; set; }
        DbSet<EMS_AUTOEX_UPLOAD_ERROR> EMS_AUTOEX_UPLOAD_ERRORS { get; set; }
        DbSet<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LISTS { get; set; }
        DbSet<EMS_AUTOEX_COMPANY_FILTER> EMS_AUTOEX_COMPANY_FILTERS { get; set; }
        DbSet<EMS_SCHEDULE> EMS_SCHEDULES { get; set; }
        DbSet<EMS_BROKER_INTERFACE_LIST> EMS_BROKER_INTERFACE_LISTS { get; set; }
        DbSet<EMS_COMPANY_BROKER_INTERFACE> EMS_COMPANY_BROKER_INTERFACES { get; set; }
        DbSet<IMP_MASTERINPUT> IMP_MASTERINPUTS { get; set; }
        DbSet<IMP_DELIMITER_VALIDATION> IMP_DELIMITER_VALIDATIONS { get; set; }
        DbSet<IMP_DETAILINPUT> IMP_DETAILINPUTS { get; set; }
        DbSet<EMS_AUTOEX_COMPANY_CONFIG> EMS_AUTOEX_COMPANY_CONFIGS { get; set; }
        DbSet<EMS_STOCK_EXCHANGE> EMS_STOCK_EXCHANGES { get; set; }
        DbSet<EMS_STOCK_EXCHANGE_TICKERS> EMS_STOCK_EXCHANGE_TICKERS { get; set; }
        DbSet<EMS_EXCHANGE_HOLIDAY> EMS_EXCHANGE_HOLIDAYS { get; set; }
        DbSet<EMS_BANK_HOLIDAY> EMS_BANK_HOLIDAYS { get; set; }
        DbSet<EMS_COMP_BROKER_REL_SETTING> EMS_COMP_BROKER_REL_SETTINGS { get; set; }
        DbSet<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD> EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD { get; set; }
        DbSet<EMS_BROKER_PART_GROUP> EMS_BROKER_PART_GROUPS { get; set; }
        DbSet<EMS_BROKER_SPRTD_DIST_METHOD> EMS_BROKER_SPRTD_DIST_METHODS { get; set; }
        DbSet<EMS_BROKER_SPRTD_TRANS_TYPE> EMS_BROKER_SPRTD_TRANS_TYPES { get; set; }
        DbSet<EMS_BROKER_TRANS_TYPE> EMS_BROKER_TRANS_TYPES { get; set; }
        DbSet<EMS_FIX_BROKER_SESSION> EMS_FIX_BROKER_SESSIONS { get; set; }
        DbSet<EMS_BROKER> EMS_BROKERS { get; set; }
        DbSet<EMS_BROKER_ONLINE_TEXT> EMS_BROKER_ONLINE_TEXT { get; set; }
        DbSet<EMS_BROKER_FIX_TAG> EMS_BROKER_FIX_TAGS { get; set; }
        DbSet<EMS_COMPANY_BROKER> EMS_COMPANY_BROKERS { get; set; }
        DbSet<EMS_TIER_SCHEDULE_TYPE> EMS_TIER_SCHEDULE_TYPES { get; set; }
        DbSet<EMS_COMPANY_BROKER_TIER> EMS_COMPANY_BROKER_TIERS { get; set; }
        DbSet<EMS_TIER_SCHEDULE> EMS_TIER_SCHEDULES { get; set; }
        DbSet<EMS_BROKER_DIST_METHOD> EMS_BROKER_DIST_METHODS { get; set; }
        DbSet<EMS_BROKER_SUPPORT> EMS_BROKER_SUPPORTS { get; set; }
        DbSet<EMS_COMPANY_BROKER_FEE> EMS_COMPANY_BROKER_FEES { get; set; }
        DbSet<EMS_BROKER_FEE> EMS_BROKER_FEES { get; set; }
        DbSet<BS__EMS_COMPANY> BS__EMS_COMPANIES { get; set; }
        DbSet<BS__EMS_COMPANY_ROLE> BS__EMS_COMPANY_ROLES { get; set; }
        DbSet<BS__EMS_COMPANY_ROLE_USER> BS__EMS_COMPANY_ROLE_USERS { get; set; }
        DbSet<BS__COMPANY_LOOKUP_CATEGORY> BS__COMPANY_LOOKUP_CATEGORIES { get; set; }
        DbSet<EMS_COMPANY_CURRENCY> EMS_COMPANY_CURRENCIES { get; set; }
        DbSet<EMS_COMPANY_EXTENDED> EMS_COMPANY_EXTENDED { get; set; }
        DbSet<EMS_COMPANY_CONTACT> EMS_COMPANY_CONTACTS { get; set; }
        DbSet<EMS_ONLINE_TEXT_PURPOSE> EMS_ONLINE_TEXT_PURPOSES { get; set; }
        DbSet<EMS_LIMIT_ORDER_CHANGE_TYPE> EMS_LIMIT_ORDER_CHANGE_TYPES { get; set; }
        DbSet<EMS_TAX_ENTITY> EMS_TAX_ENTITIES { get; set; }
        DbSet<EMS_TAX_ENTITY_RATE> EMS_TAX_ENTITY_RATES { get; set; }
        DbSet<EMS_ALLOWABLE_LOGIN_IP_ADDR> EMS_ALLOWABLE_LOGIN_IP_ADDR { get; set; }
        DbSet<EMS_COMPANY_AUTH_USER> EMS_COMPANY_AUTH_USERS { get; set; }
        DbSet<EMS_COMPANY_AUTH> EMS_COMPANY_AUTH { get; set; }
        DbSet<EMS_COMPANY_PRICE_FEED_CONFIG> EMS_COMPANY_PRICE_FEED_CONFIGS { get; set; }
        DbSet<EMS_SSO_PROVIDER> EMS_SSO_PROVIDERS { get; set; }
        DbSet<EMS_SSO_PRIVATE_CERTIFICATE> EMS_SSO_PRIVATE_CERTIFICATES { get; set; }
        DbSet<EMS_SSO_FEDERATIONID_MAP> EMS_SSO_FEDERATIONID_MAP { get; set; }
        DbSet<EMS_SORT_BUCKETS> EMS_SORT_BUCKETS { get; set; }
        DbSet<EMS_COMPANY_FILE_DATA> EMS_COMPANY_FILE_DATA { get; set; }
        DbSet<EMS_COMPANY_FILE> EMS_COMPANY_FILES { get; set; }
        DbSet<EMS_COMPANY_CLONED> EMS_COMPANY_CLONED { get; set; }
        DbSet<EMS_COMPANY_ENCRYPTIONKEYS> EMS_COMPANY_ENCRYPTIONKEYS { get; set; }
        DbSet<EMS_COMPANY_EXTRACTS> EMS_COMPANY_EXTRACTS { get; set; }
        DbSet<EMS_COMPANY_SOFT_DELETES> EMS_COMPANY_SOFT_DELETES { get; set; }
        DbSet<EMS_DEL_SUPPLEMENTAL_OVERRIDES> EMS_DEL_SUPPLEMENTAL_OVERRIDES { get; set; }
        DbSet<EMS_DOCUMENT_IMAGE> EMS_DOCUMENT_IMAGES { get; set; }
        DbSet<EMS_PRICE_FEED_ERROR_LOG> EMS_PRICE_FEED_ERROR_LOGS { get; set; }
        DbSet<EMS_VENDOR_COMPANY> EMS_VENDOR_COMPANY { get; set; }
        DbSet<EMS_VENDOR_SERVICE> EMS_VENDOR_SERVICES { get; set; }
        DbSet<EMS_COMPANY_FILE_TYPE> EMS_COMPANY_FILE_TYPES { get; set; }
        DbSet<EMS_SSO_TOKEN_TRACKING> EMS_SSO_TOKEN_TRACKING { get; set; }
        DbSet<BS__EMS_WEB_SITE_SESSION_SSO> BS__EMS_WEB_SITE_SESSION_SSO { get; set; }
        DbSet<BS__EMS_SAR> BS__EMS_SARS { get; set; }
        DbSet<BS__EMS_OPTION_GRANT> BS__EMS_OPTION_GRANTS { get; set; }
        DbSet<BS__EMS_WARRANT> BS__EMS_WARRANTS { get; set; }
        DbSet<BS__EMS_OPTION_GRANT_NEXT_NUM> BS__EMS_OPTION_GRANT_NEXT_NUMS { get; set; }
        DbSet<EMS_RS_TAX_PMNT_METHOD> EMS_RS_TAX_PMNT_METHODS { get; set; }
        DbSet<EMS_PROP_RS_TAX_PMNT_METHOD> EMS_PROP_RS_TAX_PMNT_METHODS { get; set; }
        DbSet<EMS_TAX_PAYMENT_METHOD_TYPE> EMS_TAX_PAYMENT_METHOD_TYPES { get; set; }
        DbSet<EMS_TRANSACTION_TYPE> EMS_TRANSACTION_TYPES { get; set; }
        DbSet<EMS_RS_AWARD> EMS_RS_AWARDS { get; set; }
        DbSet<EMS_AWARD_TYPE> EMS_AWARD_TYPES { get; set; }
        DbSet<EMS_AWARD> EMS_AWARDS { get; set; }
        DbSet<EMS_AWARD_LOAN> EMS_AWARD_LOANS { get; set; }
        DbSet<BS__EMS_NQSO_STATE_LIMITATIONS> BS__EMS_NQSO_STATE_LIMITATIONS { get; set; }
        DbSet<EMS_OPTION_TRANSFER> EMS_OPTION_TRANSFERS { get; set; }
        DbSet<EMS_AWARDTYPE_TRNXTYPE> EMS_AWARDTYPE_TRNXTYPES { get; set; }
        DbSet<EMS_RS_AWARD_TX_PMNT_METHOD> EMS_RS_AWARD_TX_PMNT_METHODS { get; set; }
        DbSet<EMS_RS_AWARD_CANCELLATION> EMS_RS_AWARD_CANCELLATIONS { get; set; }
        DbSet<EMS_STOCK_REPURCHASE> EMS_STOCK_REPURCHASES { get; set; }
        DbSet<EMS_RS_AWARD_BANKING> EMS_RS_AWARD_BANKING { get; set; }
        DbSet<EMS_ISO_DD> EMS_ISO_DD { get; set; }
        DbSet<EMS_LOAN> EMS_LOANS { get; set; }
        DbSet<EMS_LOAN_WINDOW> EMS_LOAN_WINDOWS { get; set; }
        DbSet<EMS_LOAN_WINDOW_INTEREST_RATE> EMS_LOAN_WINDOW_INTEREST_RATES { get; set; }
        DbSet<EMS_LOAN_PAYMENT> EMS_LOAN_PAYMENTS { get; set; }
        DbSet<EMS_FVO_FROM_AWARDS_FILE> EMS_FVO_FROM_AWARDS_FILES { get; set; }
        DbSet<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENTS { get; set; }
        DbSet<EMS_AWARD_GRANT_CODE> EMS_AWARD_GRANT_CODES { get; set; }
        DbSet<EMS_CONNECTOR_KEYNAME> EMS_CONNECTOR_KEYNAMES { get; set; }
        DbSet<EMS_CONNECTOR_KEY> EMS_CONNECTOR_KEYS { get; set; }
        DbSet<EMS_CONNECTOR_AWARD_PROP> EMS_CONNECTOR_AWARD_PROPS { get; set; }
        DbSet<EMS_CONNECTOR_GRANT_PROP> EMS_CONNECTOR_GRANT_PROPS { get; set; }
        DbSet<EMS_CONNECTOR_EQHOLDER_PROP> EMS_CONNECTOR_EQHOLDER_PROP { get; set; }
        DbSet<EMS_CONNECTOR_COMPANY_PROP> EMS_CONNECTOR_COMPANY_PROP { get; set; }
        DbSet<BS__EMS_SECURITIES> BS__EMS_SECURITIES { get; set; }
        DbSet<EMS_PROPOSED_SECURITIES> EMS_PROPOSED_SECURITIES { get; set; }
        DbSet<BS__EMS_SECURITY_SCHEDULE> BS__EMS_SECURITY_SCHEDULE { get; set; }
        DbSet<EMS_PROPOSED_SECURITY_SCHEDULE> EMS_PROPOSED_SECURITY_SCHEDULES { get; set; }
        DbSet<BS__EMS_SECURITIES_AUTH_SHARES> BS__EMS_SECURITIES_AUTH_SHARES { get; set; }
        DbSet<EMS_PROPOSED_SECURITY_AUTH_SHARES> EMS_PROPOSED_SECURITY_AUTH_SHARES { get; set; }
        DbSet<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUES { get; set; }
        DbSet<BS__EMS_SECURITY_MARKET_PRICE> BS__EMS_SECURITY_MARKET_PRICES { get; set; }
        DbSet<BS__EMS_SECURITY_SPLIT> BS__EMS_SECURITY_SPLITS { get; set; }
        DbSet<BS__EMS_BLACKOUT_PERIOD> BS__EMS_BLACKOUT_PERIODS { get; set; }
        DbSet<EMS_BLACKOUT_PERIOD> EMS_BLACKOUT_PERIODS { get; set; }
        DbSet<EMS_BLACKOUT_PERIOD_CATEGORIES> EMS_BLACKOUT_PERIOD_CATEGORIES { get; set; }
        DbSet<EMS_BLACKOUT_PERIOD_ELECTION> EMS_BLACKOUT_PERIOD_ELECTIONS { get; set; }
        DbSet<BS__EMS_DIVIDEND> BS__EMS_DIVIDENDS { get; set; }
        DbSet<EMS_DIVIDEND> EMS_DIVIDENDS { get; set; }
        DbSet<EMS_DIVIDEND_TRANSACT> EMS_DIVIDEND_TRANSACTS { get; set; }
        DbSet<EMS_EXERCISE_ORDER_CANC_REASON> EMS_EXERCISE_ORDER_CANC_REASONS { get; set; }
        DbSet<EMS_EXERCISE_ACTION> EMS_EXERCISE_ACTIONS { get; set; }
        DbSet<EMS_EXERCISE_ACTION_TYPE> EMS_EXERCISE_ACTION_TYPES { get; set; }
        DbSet<EMS_EXERCISE_COST_TYPE> EMS_EXERCISE_COST_TYPES { get; set; }
        DbSet<EMS_EXERCISE_COST> EMS_EXERCISE_COSTS { get; set; }
        DbSet<EMS_EXERCISE_PARAMETER> EMS_EXERCISE_PARAMETERS { get; set; }
        DbSet<BS__EMS_STOCK_OPTION_EXERCISE> BS__EMS_STOCK_OPTION_EXERCISES { get; set; }
        DbSet<BS__EMS_SAR_EXERCISE> BS__EMS_SAR_EXERCISES { get; set; }
        DbSet<EMS_LOAN_EXERCISE> EMS_LOAN_EXERCISES { get; set; }
        DbSet<EMS_EXERCISE_TRANSACTION> EMS_EXERCISE_TRANSACTIONS { get; set; }
        DbSet<EMS_LTEIP_PLAN> EMS_LTEIP_PLANS { get; set; }
        DbSet<EMS_LTEIP_PERF_PERIOD> EMS_LTEIP_PERF_PERIODS { get; set; }
        DbSet<EMS_LTEIP_PLAN_PAYOUT> EMS_LTEIP_PLAN_PAYOUTS { get; set; }
        DbSet<EMS_LTEIP_AWARD_PAYOUT> EMS_LTEIP_AWARD_PAYOUTS { get; set; }
        DbSet<EMS_LTEIP_AWARD> EMS_LTEIP_AWARDS { get; set; }
        DbSet<EMS_PLAN> EMS_PLANS { get; set; }
        DbSet<EMS_PSU_PLAN_PARAMETERS> EMS_PSU_PLAN_PARAMETERS { get; set; }
        DbSet<BS__EMS_STOCK_OPTION_PLAN> BS__EMS_STOCK_OPTION_PLANS { get; set; }
        DbSet<EMS_PROPOSED_PLAN> EMS_PROPOSED_PLANS { get; set; }
        DbSet<BS__EMS_PLAN_RESERVE_SHARES> BS__EMS_PLAN_RESERVE_SHARES { get; set; }
        DbSet<BS__EMS_RESTRICTION_EXEMPTED> BS__EMS_RESTRICTION_EXEMPTED { get; set; }
        DbSet<BS__EMS_STK_OPT_PLAN_PROVISION> BS__EMS_STK_OPT_PLAN_PROVISIONS { get; set; }
        DbSet<EMS_PLAN_PAYMENT_METHOD> EMS_PLAN_PAYMENT_METHODS { get; set; }
        DbSet<EMS_PROP_PLAN_PAYMENT_METHOD> EMS_PROP_PLAN_PAYMENT_METHODS { get; set; }
        DbSet<EMS_PAYMENT_METHOD> EMS_PAYMENT_METHODS { get; set; }
        DbSet<EMS_ROUNDING> EMS_ROUNDINGS { get; set; }
        DbSet<EMS_ROUNDING_PURPOSE> EMS_ROUNDING_PURPOSES { get; set; }
        DbSet<EMS_PLAN_TERM_ACTION> EMS_PLAN_TERM_ACTIONS { get; set; }
        DbSet<EMS_PLAN_RESERVE_FACTOR> EMS_PLAN_RESERVE_FACTORS { get; set; }
        DbSet<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATIONS { get; set; }
        DbSet<EMS_PLAN_FMV_DEFINITION_TYPE> EMS_PLAN_FMV_DEFINITION_TYPES { get; set; }
        DbSet<EMS_PLAN_FMV_DEFINITION> EMS_PLAN_FMV_DEFINITIONS { get; set; }
        DbSet<EMS_PLAN_DIV_EQUIV> EMS_PLAN_DIV_EQUIV { get; set; }
        DbSet<EMS_PERF_SCHEDULE_2_PLAN> EMS_PERF_SCHEDULE_2_PLANS { get; set; }
        DbSet<EMS_DIV_EQUIV_PAYMENT> EMS_DIV_EQUIV_PAYMENTS { get; set; }
        DbSet<EMS_DIV_EQUIVALENTS> EMS_DIV_EQUIVALENTS { get; set; }
        DbSet<EMS_DEU_CANCELLATION> EMS_DEU_CANCELLATIONS { get; set; }
        DbSet<EMS_FORFEITURE_EXP_PERCENTAGE> EMS_FORFEITURE_EXP_PERCENTAGES { get; set; }
        DbSet<EMS_ANALYTICS_PERFORMANCE_FACTOR> EMS_ANALYTICS_PERFORMANCE_FACTORS { get; set; }
        DbSet<EMS_EXPECTED_VEST_FACTOR> EMS_EXPECTED_VEST_FACTORS { get; set; }
        DbSet<EMS_EQUITYHOLDER> EMS_EQUITYHOLDERS { get; set; }
        DbSet<EMS_EQUITYHOLDER_ADVISOR> EMS_EQUITYHOLDER_ADVISORS { get; set; }
        DbSet<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA { get; set; }
        DbSet<EMS_EQUITYHOLDER_CONTACT> EMS_EQUITYHOLDER_CONTACTS { get; set; }
        DbSet<EMS_EQUITYHOLDER_LOCATION> EMS_EQUITYHOLDER_LOCATIONS { get; set; }
        DbSet<EMS_EQUITYHOLDER_LOOKUP_CATEG> EMS_EQUITYHOLDER_LOOKUP_CATEG { get; set; }
        DbSet<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISORS { get; set; }
        DbSet<EMS_EQUITYHOLDER_TAX_ENTITY> EMS_EQUITYHOLDER_TAX_ENTITIES { get; set; }
        DbSet<EMS_EQUITYHOLDER_GROUP> EMS_EQUITYHOLDER_GROUPS { get; set; }
        DbSet<EMS_EQUITYHOLDER_GROUP_MEMBER> EMS_EQUITYHOLDER_GROUP_MEMBERS { get; set; }
        DbSet<EMS_EQH_TAX_DISTRIBUTION> EMS_EQH_TAX_DISTRIBUTIONS { get; set; }
        DbSet<EMS_EQH_COST_SHARING> EMS_EQH_COST_SHARING { get; set; }
        DbSet<EMS_PARTICIPANT_DOCUMENT> EMS_PARTICIPANT_DOCUMENTS { get; set; }
        DbSet<EMS_PARTICIPANT_DOCUMENT_CAT> EMS_PARTICIPANT_DOCUMENT_CAT { get; set; }
        DbSet<EMS_PARTICIPANT_DOCUMENT_LINK> EMS_PARTICIPANT_DOCUMENT_LINKS { get; set; }
        DbSet<EMS_PARTICIPANT_DOCUMENT_FILE> EMS_PARTICIPANT_DOCUMENT_FILES { get; set; }
        DbSet<EMS_PARTICIPANT_DOCUMENT_CNTR> EMS_PARTICIPANT_DOCUMENT_CNTR { get; set; }
        DbSet<ESPP_PLAN> ESPP_PLANS { get; set; }
        DbSet<ESPP_VOLATILITY_RATE> ESPP_VOLATILITY_RATES { get; set; }
        DbSet<ESPP_PLAN_FMV_DEFINITION> ESPP_PLAN_FMV_DEFINITIONS { get; set; }
        DbSet<ESPP_OFFERING_PERIOD> ESPP_OFFERING_PERIODS { get; set; }
        DbSet<ESPP_PAYROLL_ELECTION> ESPP_PAYROLL_ELECTIONS { get; set; }
        DbSet<ESPP_PAYROLL_ELECTION_HISTORY> ESPP_PAYROLL_ELECTION_HISTORY { get; set; }
        DbSet<ESPP_PURCHASE> ESPP_PURCHASES { get; set; }
        DbSet<ESPP_PURCHASE_PERIOD> ESPP_PURCHASE_PERIODS { get; set; }
        DbSet<ESPP_PLAN_RESERVE_SHARES> ESPP_PLAN_RESERVE_SHARES { get; set; }
        DbSet<ESPP_RNDG_AND_PRCSN> ESPP_RNDG_AND_PRCSN { get; set; }
        DbSet<ESPP_RNDG_AND_PRCSN_PURPOSE> ESPP_RNDG_AND_PRCSN_PURPOSES { get; set; }
        DbSet<ESPP_YR_CONTRIBS> ESPP_YR_CONTRIBS { get; set; }
        DbSet<ESPP_ENROLLMENT_PERIOD> ESPP_ENROLLMENT_PERIODS { get; set; }
        DbSet<ESPP_EMPLOYEE_TRANSACTION> ESPP_EMPLOYEE_TRANSACTIONS { get; set; }
        DbSet<ESPP_SALE_DISP_PURCH_LOT> ESPP_SALE_DISP_PURCH_LOTS { get; set; }
        DbSet<ESPP_EMPLOYEE_ENROLLMENT> ESPP_EMPLOYEE_ENROLLMENTS { get; set; }
        DbSet<ESPP_DISPOSITIONS> ESPP_DISPOSITIONS { get; set; }
        DbSet<ESPP_FORFEITURE_EXP_PERCENTAGE> ESPP_FORFEITURE_EXP_PERCENTAGES { get; set; }
        DbSet<ESPP_ELIGIBILITY> ESPP_ELIGIBILITIES { get; set; }
        DbSet<ESPP_NOTIFICATION_PREFERENCE> ESPP_NOTIFICATION_PREFERENCE { get; set; }
        DbSet<BS__LOOKUP_CATEGORY> BS__LOOKUP_CATEGORIES { get; set; }
        DbSet<BS__LOOKUP_VALUE> BS__LOOKUP_VALUES { get; set; }
        DbSet<BS__LOOKUP_VALUE_CATALOG> BS__LOOKUP_VALUE_CATALOGS { get; set; }
        DbSet<EMS_LOOKUP_CATEGORY_TYPE> EMS_LOOKUP_CATEGORY_TYPES { get; set; }
        DbSet<BS__EMS_STATUS_CODE_LOOKUP> BS__EMS_STATUS_CODE_LOOKUPS { get; set; }
        DbSet<EMS_APP_VERSION> EMS_APP_VERSIONS { get; set; }
        DbSet<EMS_WORKFLOW_STEP> EMS_WORKFLOW_STEPS { get; set; }
        DbSet<EMS_WORKFLOW_TYPE> EMS_WORKFLOW_TYPES { get; set; }
        DbSet<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUES { get; set; }
        DbSet<EMS_WORKFLOW_ITEM> EMS_WORKFLOW_ITEMS { get; set; }
        DbSet<EMS_WORKFLOW_ITEM_CODE> EMS_WORKFLOW_ITEM_CODES { get; set; }
        DbSet<EMS_WORKFLOW_ITEM_CODE_TYPE> EMS_WORKFLOW_ITEM_CODE_TYPES { get; set; }
        DbSet<EMS_WORKFLOW_NOTIFICATION> EMS_WORKFLOW_NOTIFICATIONS { get; set; }
        DbSet<EMS_WORKFLOW_NOTIFICATION_LIST> EMS_WORKFLOW_NOTIFICATION_LISTS { get; set; }
        DbSet<EMS_WORKFLOW_EMAIL> EMS_WORKFLOW_EMAILS { get; set; }
        DbSet<EMS_JOB_QUEUE> EMS_JOB_QUEUES { get; set; }
        DbSet<EMS_JOB_PARMS> EMS_JOB_PARMS { get; set; }
        DbSet<EMS_JOB_QUEUE_LOG> EMS_JOB_QUEUE_LOGS { get; set; }
        DbSet<EMS_JOB_PRIORITIES> EMS_JOB_PRIORITIES { get; set; }
        DbSet<EMS_JOB_TYPES> EMS_JOB_TYPES { get; set; }
        DbSet<EMS_JOB_STATUS_CODES> EMS_JOB_STATUS_CODES { get; set; }
        DbSet<EMS_REPORT_BATCH_SCHEDULE> EMS_REPORT_BATCH_SCHEDULES { get; set; }
        DbSet<EMS_REPORT_BATCH_PARM> EMS_REPORT_BATCH_PARMS { get; set; }
        DbSet<EMS_REPORT_BATCH> EMS_REPORT_BATCH { get; set; }
        DbSet<EMS_REPORT_BATCH_ENTRY> EMS_REPORT_BATCH_ENTRY { get; set; }
        DbSet<EMS_REPORT_BATCH_AWARD_TYPE> EMS_REPORT_BATCH_AWARD_TYPES { get; set; }
        DbSet<EMS_REPORT_BATCH_REPORT_PARAM> EMS_REPORT_BATCH_REPORT_PARAMS { get; set; }
        DbSet<EMS_APP_SERVICE_REGISTRY> EMS_APP_SERVICE_REGISTRY { get; set; }
        DbSet<EMS_APP_SERVICE_PRIORITY_OVR> EMS_APP_SERVICE_PRIORITY_OVR { get; set; }
        DbSet<EMS_APP_SERVICE_VALIDATION> EMS_APP_SERVICE_VALIDATION { get; set; }
        DbSet<IMP_IMPORTERPARAMETERTABLE> IMP_IMPORTERPARAMETERTABLE { get; set; }
        DbSet<EMS_REPORT> EMS_REPORTS { get; set; }
        DbSet<EMS_REPORT_DISPLAY_PARM_GROUP> EMS_REPORT_DISPLAY_PARM_GROUPS { get; set; }
        DbSet<EMS_REPORT_PARAMETER> EMS_REPORT_PARAMETERS { get; set; }
        DbSet<EMS_REPORT_COMPANY> EMS_REPORT_COMPANY { get; set; }
        DbSet<EMS_REPORT_SQL> EMS_REPORT_SQL { get; set; }
        DbSet<EMS_REPORT_COLUMN> EMS_REPORT_COLUMNS { get; set; }
        DbSet<EMS_REPORT_GROUP_VISIBILITY> EMS_REPORT_GROUP_VISIBILITY { get; set; }
        DbSet<EMS_REPORT_COLUMN_GROUP> EMS_REPORT_COLUMN_GROUPS { get; set; }
        DbSet<EMS_REPORT_DISPLAY_PARM_GROUP1> EMS_REPORT_DISPLAY_PARM_GROUP1 { get; set; }
        DbSet<EMS_REPORT_ROLE_VISIBILITY> EMS_REPORT_ROLE_VISIBILITY { get; set; }
        DbSet<EMS_REPORT_PARAMETER_GROUP> EMS_REPORT_PARAMETER_GROUP { get; set; }
        DbSet<EMS_REPORT_PARAMETER_GROUP1> EMS_REPORT_PARAMETER_GROUP1 { get; set; }
        DbSet<EMS_REPORT_PARAMETER_GROUP2> EMS_REPORT_PARAMETER_GROUP2 { get; set; }
        DbSet<EMS_REPORT_PARAMETER_TEMPLATE> EMS_REPORT_PARAMETER_TEMPLATES { get; set; }
        DbSet<EMS_REPORT_SELECTION_SETTINGS> EMS_REPORT_SELECTION_SETTINGS { get; set; }
        DbSet<EMS_REPORT_ERROR_LOG> EMS_REPORT_ERROR_LOGS { get; set; }
        DbSet<EMS_OPTION_EXPECTED_LIFE> EMS_OPTION_EXPECTED_LIVES { get; set; }
        DbSet<EMS_PERFORMANCE_FLAG> EMS_PERFORMANCE_FLAGS { get; set; }
        DbSet<EMS_PEER_GROUP_VOL_CALC> EMS_PEER_GROUP_VOL_CALC { get; set; }
        DbSet<EMS_PEER_GRP_CALC_TICKERS> EMS_PEER_GRP_CALC_TICKERS { get; set; }
        DbSet<EMS_PEER_GROUP_PROFILE> EMS_PEER_GROUP_PROFILES { get; set; }
        DbSet<EMS_PEER_GROUP_TICKER_PRICES> EMS_PEER_GROUP_TICKER_PRICES { get; set; }
        DbSet<EMS_PEER_GROUP_TICKERS> EMS_PEER_GROUP_TICKERS { get; set; }
        DbSet<BS__EMS_VESTING_SCHEDULE> BS__EMS_VESTING_SCHEDULES { get; set; }
        DbSet<BS__EMS_VESTING_SCHED_SEGMENT> BS__EMS_VESTING_SCHED_SEGMENTS { get; set; }
        DbSet<EMS_REPORT_CATEGORY> EMS_REPORT_CATEGORIES { get; set; }
        DbSet<EMS_REPORT_SUBCATEGORY> EMS_REPORT_SUBCATEGORIES { get; set; }
        DbSet<EMS_USER_PREFERENCE> EMS_USER_PREFERENCES { get; set; }
        DbSet<EMS_USER_PREFERENCE_TYPE> EMS_USER_PREFERENCE_TYPES { get; set; }
        DbSet<BS__EMS_VESTING_TEMPLATE> BS__EMS_VESTING_TEMPLATES { get; set; }
        DbSet<BS__EMS_VESTING_TMPLT_SEGMENT> BS__EMS_VESTING_TMPLT_SEGMENTS { get; set; }
        DbSet<EMS_PERF_SCHEDULE> EMS_PERF_SCHEDULES { get; set; }
        DbSet<EMS_WEB_SITE_LOG> EMS_WEB_SITE_LOGS { get; set; }
        DbSet<EMS_REPORT_AUDIENCE> EMS_REPORT_AUDIENCES { get; set; }
        DbSet<EMS_REPORT_FREQUENCY> EMS_REPORT_FREQUENCIES { get; set; }
        DbSet<EMS_AWARD_LABEL> EMS_AWARD_LABELS { get; set; }
        DbSet<EMS_PERF_SEGMENT_METRIC> EMS_PERF_SEGMENT_METRICS { get; set; }
        DbSet<EMS_RECHARGE_ENTITY> EMS_RECHARGE_ENTITIES { get; set; }
        DbSet<EMS_RECHARGE_EXER_MARKET_VAL> EMS_RECHARGE_EXER_MARKET_VAL { get; set; }
        DbSet<EMS_RECHARGE_ALLOC_RULE> EMS_RECHARGE_ALLOC_RULE { get; set; }
        DbSet<EMS_RECHARGE_COUNTRY_RULE> EMS_RECHARGE_COUNTRY_RULE { get; set; }
        DbSet<EMS_TAXABLE_GAIN_RULE> EMS_TAXABLE_GAIN_RULE { get; set; }
        DbSet<EMS_TAX_ITEM> EMS_TAX_ITEMS { get; set; }
        DbSet<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LISTS { get; set; }
        DbSet<EMS_TAX_ITEM_DETAIL> EMS_TAX_ITEM_DETAILS { get; set; }
        DbSet<EMS_TAX_ITEM_TRANSACTIONS> EMS_TAX_ITEM_TRANSACTIONS { get; set; }
        DbSet<EMS_TAX_ITEM_WITHHOLDING> EMS_TAX_ITEM_WITHHOLDINGS { get; set; }
        DbSet<EMS_TRANSACTION> EMS_TRANSACTIONS { get; set; }
        DbSet<EMS_EQUITYHOLDER_YTD_COMP> EMS_EQUITYHOLDER_YTD_COMP { get; set; }
        DbSet<BS__EMS_STOCK_OPT_EXER_NXT_NUM> BS__EMS_STOCK_OPT_EXER_NXT_NUM { get; set; }
        DbSet<EMS_OPTION_FAIR_VALUE_DETAILS> EMS_OPTION_FAIR_VALUE_DETAILS { get; set; }
        DbSet<EMS_OPTION_CANCELLATION> EMS_OPTION_CANCELLATIONS { get; set; }
        DbSet<EMS_OPT_EXP_OVR> EMS_OPT_EXP_OVR { get; set; }
        DbSet<EMS_OPTION_GRANT_PARAMETER> EMS_OPTION_GRANT_PARAMETERS { get; set; }
        DbSet<EMS_OPTION_TERM_ACTION> EMS_OPTION_TERM_ACTIONS { get; set; }
        DbSet<EMS_OPTION_DTA_BALANCE> EMS_OPTION_DTA_BALANCE { get; set; }
        DbSet<EMS_RS_AWARD_RELEASED> EMS_RS_AWARD_RELEASED { get; set; }
        DbSet<EMS_RS_AWARD_PARAMETER> EMS_RS_AWARD_PARAMETERS { get; set; }
        DbSet<EMS_RSU_DEFERRAL> EMS_RSU_DEFERRALS { get; set; }
        DbSet<EMS_RS_TAXABLE_EVENT> EMS_RS_TAXABLE_EVENTS { get; set; }
        DbSet<EMS_RS_EXP_OVR> EMS_RS_EXP_OVR { get; set; }
        DbSet<EMS_RS_FAIR_VALUE_DETAILS> EMS_RS_FAIR_VALUE_DETAILS { get; set; }
        DbSet<EMS_RS_AWARD_TERM_ACTION> EMS_RS_AWARD_TERM_ACTIONS { get; set; }
        DbSet<EMS_RS_DTA_BALANCE> EMS_RS_DTA_BALANCE { get; set; }
        DbSet<EMS_PERFORMANCE_AWARD_TYPE> EMS_PERFORMANCE_AWARD_TYPES { get; set; }
        DbSet<EMS_PERFORMANCE_TREATMENT_TYPE> EMS_PERFORMANCE_TREATMENT_TYPES { get; set; }
        DbSet<EMS_PLAN_AWARD_TYPE> EMS_PLAN_AWARD_TYPES { get; set; }
        DbSet<EMS_PARTICIPANT_HOME_PAGE_MSG> EMS_PARTICIPANT_HOME_PAGE_MSGS { get; set; }
        DbSet<EMS_SERVICE_PERIOD_OVERRIDE> EMS_SERVICE_PERIOD_OVERRIDES { get; set; }
        DbSet<EMS_EVENT_PERFORMANCE_MONITOR> EMS_EVENT_PERFORMANCE_MONITORS { get; set; }
        DbSet<EMS_USER_AT_LARGE> EMS_USER_AT_LARGE { get; set; }
        DbSet<EMS_REPORT_FILTERS> EMS_REPORT_FILTERS { get; set; }
        DbSet<EMS_WORKFLOW_CONFIGURATION> EMS_WORKFLOW_CONFIGURATIONS { get; set; }
        DbSet<EMS_WORKFLOW_ALERT> EMS_WORKFLOW_ALERTS { get; set; }
        DbSet<EMS_ORDER> EMS_ORDERS { get; set; }
        DbSet<EMS_ORDER_NEXT_NUM> EMS_ORDER_NEXT_NUM { get; set; }
        DbSet<EMS_ORDER_TYPE> EMS_ORDER_TYPES { get; set; }
        DbSet<EMS_IMPORT_SECURITY> EMS_IMPORT_SECURITY { get; set; }
        DbSet<IMP_RUNLOG> IMP_RUNLOG { get; set; }
        DbSet<IMP_ERRORLOG> IMP_ERRORLOG { get; set; }
        DbSet<IMP_ERRORLOG_CACHE> IMP_ERRORLOG_CACHE { get; set; }
        DbSet<EMS_IMP_ERROR_CODES> EMS_IMP_ERROR_CODES { get; set; }
        DbSet<EMS_SECTION16_EVENT_LOG> EMS_SECTION16_EVENT_LOG { get; set; }
        DbSet<EMS_INTG> EMS_INTG { get; set; }
        DbSet<EMS_INTG_PROVIDER> EMS_INTG_PROVIDERS { get; set; }
        DbSet<EMS_INTG_TYPE> EMS_INTG_TYPES { get; set; }
        DbSet<EMS_INTG_LOG_STATUS> EMS_INTG_LOG_STATUS { get; set; }
        DbSet<EMS_INTG_EVENT_LOG> EMS_INTG_EVENT_LOGS { get; set; }
        DbSet<EMS_INTG_VALIDATION_ERRORS> EMS_INTG_VALIDATION_ERRORS { get; set; }
        DbSet<EMS_INTG_TARGET_TYPE> EMS_INTG_TARGET_TYPES { get; set; }
        DbSet<EMS_INTG_DATASET> EMS_INTG_DATASETS { get; set; }
        DbSet<EMS_INTG_DATASET_TYPE> EMS_INTG_DATASET_TYPES { get; set; }
        DbSet<EMS_INTG_DATASET_FILE> EMS_INTG_DATASET_FILES { get; set; }
        DbSet<EMS_INTG_FILE_TYPE> EMS_INTG_FILE_TYPES { get; set; }
        DbSet<EMS_CURRENCY_EXCHANGE_RATE> EMS_CURRENCY_EXCHANGE_RATES { get; set; }
        DbSet<EMS_JOB_SCH_ERROR_LOG> EMS_JOB_SCH_ERROR_LOGS { get; set; }
        DbSet<EMS_JOB_SCH_EVENT> EMS_JOB_SCH_EVENTS { get; set; }
        DbSet<EMS_JOB_SCH_FREQUENCY_TYPE> EMS_JOB_SCH_FREQUENCY_TYPES { get; set; }
        DbSet<EMS_JOB_SCH_PERIOD_TYPE> EMS_JOB_SCH_PERIOD_TYPES { get; set; }
        DbSet<EMS_TRANSFER_QUEUE> EMS_TRANSFER_QUEUE { get; set; }
        DbSet<EMS_TRANSFER_QUEUE_STATE> EMS_TRANSFER_QUEUE_STATE { get; set; }
        DbSet<EMS_TRANSFER_EVENT_LOG> EMS_TRANSFER_EVENT_LOGS { get; set; }
        DbSet<EMS_EVENT_STATUS> EMS_EVENT_STATUS { get; set; }
        DbSet<EMS_EVENT_TYPE> EMS_EVENT_TYPES { get; set; }
        DbSet<EMS_BROKER_VALIDATION_ERROR> EMS_BROKER_VALIDATION_ERRORS { get; set; }
        DbSet<EMS_BROKER_VALIDATION_KEYNAME> EMS_BROKER_VALIDATION_KEYNAME { get; set; }
        DbSet<EMS_CONNECTOR_VALIDATION_ERROR> EMS_CONNECTOR_VALIDATION_ERRORS { get; set; }
        DbSet<EMS_CONNECTOR_COMPANY_FILE> EMS_CONNECTOR_COMPANY_FILES { get; set; }
        DbSet<EMS_CONNECTOR_COMPANY_APPROVE> EMS_CONNECTOR_COMPANY_APPROVE { get; set; }
        DbSet<EMS_CONNECTOR_FILE> EMS_CONNECTOR_FILES { get; set; }
        DbSet<EMS_CONNECTOR_FILE_TYPE> EMS_CONNECTOR_FILE_TYPES { get; set; }
        DbSet<EMS_CONNECTOR_FILE_DATATYPE> EMS_CONNECTOR_FILE_DATATYPES { get; set; }
        DbSet<EMS_CONNECTOR_CACHE> EMS_CONNECTOR_CACHE { get; set; }
        DbSet<EMS_CONNECTOR_FILE_DEPENDENCY> EMS_CONNECTOR_FILE_DEPENDENCY { get; set; }
        DbSet<EMS_CONNECTOR> EMS_CONNECTORS { get; set; }
        DbSet<EMS_CONNECTOR_PROPERTY> EMS_CONNECTOR_PROPERTY { get; set; }
        DbSet<EMS_CONNECTOR_COMPANY> EMS_CONNECTOR_COMPANY { get; set; }
        DbSet<EMS_CONNECTOR_TYPE> EMS_CONNECTOR_TYPES { get; set; }
        DbSet<EMS_CONNECTOR_INTERFACE_TYPE> EMS_CONNECTOR_INTERFACE_TYPES { get; set; }
        DbSet<EMS_CONNECTOR_RELATIONSHIP> EMS_CONNECTOR_RELATIONSHIPS { get; set; }
        DbSet<CDI_CACHE_CONTROL> CDI_CACHE_CONTROL { get; set; }
        DbSet<CDI_CACHE_TABLE> CDI_CACHE_TABLE { get; set; }
        DbSet<V_EMS_P_DOC_LINK> V_EMS_P_DOC_LINK { get; set; }
        DbSet<V_EMS_ALL_AWARDS> V_EMS_ALL_AWARDS { get; set; }
        DbSet<V_EMS_ALL_AWARDS_CALCS> V_EMS_ALL_AWARDS_CALCS { get; set; }
        DbSet<V_EMS_ALL_STATUS_AWARDS> V_EMS_ALL_STATUS_AWARDS { get; set; }
        DbSet<EMS_COMPANY_FILE_FILTER> EMS_COMPANY_FILE_FILTERS { get; set; }
        DbSet<BS__EMS_USER_PASSWORDS> BS__EMS_USER_PASSWORDS { get; set; }
        DbSet<EMS_COMPANY_NOTIFICATION> EMS_COMPANY_NOTIFICATIONS { get; set; }
        DbSet<EMS_CERTENT_INTERNAL_USER> EMS_CERTENT_INTERNAL_USERS { get; set; }
        DbSet<EMS_VIEW_ROUTE_SECURITY> EMS_VIEW_ROUTE_SECURITY { get; set; }
        DbSet<EMS_HOMEPAGE_MESSAGE> EMS_HOMEPAGE_MESSAGES { get; set; }
        DbSet<EMS_FIX_ORDER> EMS_FIX_ORDERS { get; set; }
        DbSet<EMS_FIX_ORDER_LOG> EMS_FIX_ORDER_LOG { get; set; }
        DbSet<EMS_WEB_SITE_OBJECT> EMS_WEB_SITE_OBJECTS { get; set; }
        DbSet<EMS_WEB_SITE_OBJECT_CTL> EMS_WEB_SITE_OBJECT_CTLS { get; set; }
        DbSet<EMS_OPTIONEE_USER_CODES> EMS_OPTIONEE_USER_CODES { get; set; }
        DbSet<EMS_OPTION_GRANT_BROKER_CODES> EMS_OPTION_GRANT_BROKER_CODES { get; set; }
        DbSet<EMS_RS_AWARD_BROKER_CODES> EMS_RS_AWARD_BROKER_CODES { get; set; }
        DbSet<EMS_DOCUMENT_MERGE_SQL> EMS_DOCUMENT_MERGE_SQL { get; set; }
        DbSet<EMS_DOCUMENT_MERGE_FIELDS> EMS_DOCUMENT_MERGE_FIELDS { get; set; }
        DbSet<EMS_EMPLOYEE_FORM> EMS_EMPLOYEE_FORMS { get; set; }
        DbSet<EMS_EMPLOYEE_FORM_TO_ROLE> EMS_EMPLOYEE_FORM_TO_ROLES { get; set; }
        DbSet<ESPP_ACTIVATEOP_WT> ESPP_ACTIVATEOP_WT { get; set; }
        DbSet<ESPP_EMPLOYEE_ACCOUNT> ESPP_EMPLOYEE_ACCOUNTS { get; set; }
        DbSet<ESPP_EMPLOYEE_DATA> ESPP_EMPLOYEE_DATA { get; set; }
        DbSet<ESPP_ENROLLMENT_PERIOD_CNTR> ESPP_ENROLLMENT_PERIOD_CNTR { get; set; }
        DbSet<ESPP_EQUITYHOLDER_PAYROLL_DATA> ESPP_EQUITYHOLDER_PAYROLL_DATA { get; set; }
        DbSet<EMS_FEATURE> EMS_FEATURES { get; set; }
        DbSet<EMS_FEATURE_COMPANY> EMS_FEATURE_COMPANIES { get; set; }
        DbSet<EMS_FEATURE_PARTNER> EMS_FEATURE_PARTNERS { get; set; }
        DbSet<EMS_FEATURE_PARTNER_ISSUER> EMS_FEATURE_PARTNER_ISSUERS { get; set; }
        DbSet<FEATURE_FILTER> FEATURE_FILTERS { get; set; }
        DbSet<METRICS_BDBI_CACHELOADS> METRICS_BDBI_CACHELOADS { get; set; }
        DbSet<METRICS_BDBI_DAILYDETAIL> METRICS_BDBI_DAILYDETAIL { get; set; }
        DbSet<METRICS_BDBI_DAILYSUMMARY> METRICS_BDBI_DAILYSUMMARY { get; set; }
        DbSet<METRICS_BDBI_FILETRANSFERS> METRICS_BDBI_FILETRANSFERS { get; set; }
        DbSet<ESPP_ACTIVATION> ESPP_ACTIVATION { get; set; }
        DbSet<NOTIFICATION_AUTOMATION> NOTIFICATION_AUTOMATIONS { get; set; }
        DbSet<NOTIFICATION_CONFIG> NOTIFICATION_CONFIGS { get; set; }
        DbSet<NOTIFICATION_CONFIG_NAME> NOTIFICATION_CONFIG_NAMES { get; set; }
        DbSet<NOTIFICATION_GROUP> NOTIFICATION_GROUPS { get; set; }
        DbSet<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }
        DbSet<NOTIFICATION_QUEUE_STATE> NOTIFICATION_QUEUE_STATES { get; set; }
        DbSet<NOTIFICATION_SCHEDULE> NOTIFICATION_SCHEDULES { get; set; }
        DbSet<NOTIFICATION_TEMPLATE> NOTIFICATION_TEMPLATES { get; set; }
        DbSet<NOTIFICATION_TOKEN> NOTIFICATION_TOKENS { get; set; }
        DbSet<NOTIFICATION_TRACKING_STATE> NOTIFICATION_TRACKING_STATES { get; set; }
        DbSet<NOTIFICATION_TYPE> NOTIFICATION_TYPES { get; set; }
        DbSet<NOTIFICATION_TYPE_GROUP> NOTIFICATION_TYPE_GROUPS { get; set; }
        DbSet<NOTIFICATION_TYPE_TEMPLATE> NOTIFICATION_TYPE_TEMPLATES { get; set; }
        DbSet<NOTIFICATION_EMAILSANDBOX> NOTIFICATION_EMAILSANDBOX { get; set; }
        DbSet<PARTINT_DICTIONARY_KEY> PARTINT_DICTIONARY_KEYS { get; set; }
        DbSet<PARTINT_DICTIONARY_VALUE> PARTINT_DICTIONARY_VALUES { get; set; }
        DbSet<PARTINT_ISSUER> PARTINT_ISSUERS { get; set; }
        DbSet<PARTINT_NOTIFICATION> PARTINT_NOTIFICATIONS { get; set; }
        DbSet<PARTINT_NOTIFICATION_SCHEDULE> PARTINT_NOTIFICATION_SCHEDULES { get; set; }
        DbSet<PARTINT_PARTNER> PARTINT_PARTNERS { get; set; }
        DbSet<EMS_LONG_SHARES_LOT> EMS_LONG_SHARES_LOTS { get; set; }
        DbSet<EMS_LONG_SHARES_TRANSACTION> EMS_LONG_SHARES_TRANSACTIONS { get; set; }
        DbSet<EMS_LONG_SHARES_EVENT_ERROR> EMS_LONG_SHARES_EVENT_ERRORS { get; set; }
        DbSet<EMS_LONG_SHARES_EVENT_LOG> EMS_LONG_SHARES_EVENT_LOG { get; set; }
        DbSet<EMS_LONG_SHARES_RS_SALE_INT_BATCH> EMS_LONG_SHARES_RS_SALE_INT_BATCHES { get; set; }

        DbSet<EMS_SCHEMA_PROPERTY_MAST_NAME> EMS_SCHEMA_PROPERTY_MAST_NAME { get; set; }
        DbSet<EMS_SCHEMA_PROPERTY_MAST_VALUE> EMS_SCHEMA_PROPERTY_MAST_VALUE { get; set; }
        DbSet<TOKEN_STORE> TOKEN_STORE { get; set; }
        DbSet<TOKEN_VALIDITY> TOKEN_VALIDITY { get; set; }
        DbSet<AH_AUDIT_TYPE> AH_AUDIT_TYPE { get; set; }
        DbSet<AH_AUDIT_TYPE_NODE> AH_AUDIT_TYPE_NODE { get; set; }
        DbSet<AH_AUDIT_JOIN_INFO> AH_AUDIT_JOIN_INFO { get; set; }
        
        // Seed Capital related DbSet properties
        DbSet<EmsSeedCapital> SeedCapital { get; set; }
        DbSet<EMS_PROPOSED_SEEDCAPITAL> EMS_PROPOSED_SEEDCAPITALS { get; set; }
        DbSet<EMS_SEEDCAPITAL_CONVERSIONS> SeedCapitalConversions { get; set; }
        DbSet<EmsVariableInterestRate> VariableInterestRates { get; set; }
        DbSet<EMS_INTEREST_RATE_SCHEDULE> InterestRateSchedules { get; set; }
        DbSet<EMS_SEEDCAPITAL_PAYMENT> SeedCapitalPayments { get; set; }
        DbSet<EMS_SEEDCAPITAL_SECURITY_ISSUE> EMS_SEEDCAPITAL_SEC_ISSUE { get; set; }

        //Document Management
        DbSet<DOCUMENT_ENVELOPE> DOCUMENT_ENVELOPES { get; set; }
        DbSet<DOCUMENT_ENVELOPE_DOCUMENT> DOCUMENT_ENVELOPE_DOCUMENTS { get; set; }
        DbSet<DOCUMENT_ENVELOPE_EVENT> DOCUMENT_ENVELOPE_EVENTS { get; set; }
        DbSet<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENTS { get; set; }
        DbSet<DOCUMENT_PACKAGE> DOCUMENT_PACKAGES { get; set; }
        DbSet<DOCUMENT_PACKAGE_DOCUMENT> DOCUMENT_PACKAGE_DOCUMENTS { get; set; }
        DbSet<DOCUMENT_PKG_RCPT_LINK> DOCUMENT_PKG_RCPT_LINKS { get; set; }
        DbSet<DOCUMENT_PACKAGE_RECIPIENT> DOCUMENT_PACKAGE_RECIPIENTS { get; set; }
        DbSet<DOCUMENT_PACKAGE_RELEASE> DOCUMENT_PACKAGE_RELEASES { get; set; }
        DbSet<DOCUMENT_ENVELOPE_RCPT_LINK> DOCUMENT_ENVELOPE_RCPT_LINKS { get; set; }
        DbSet<DOCUMENT_ENVELOPE_MESSAGE> DOCUMENT_ENVELOPE_MESSAGES { get; set; }
        DbSet<DOCUMENT_ENVELOPE_RELEASE_QUEUE> DOCUMENT_ENVELOPE_RELEASE_QUEUE { get; set; }

        #endregion

        // Company Contact related properties
        #region Company Contact related properties
        DbSet<COMPANY_CONTACT> COMPANY_CONTACT { get; set; }
        DbSet<COMPANY_CONTACT_DISTGROUP> COMPANY_CONTACT_DISTGROUP { get; set; }
        #endregion

        // Preclearance
        #region Preclearance
        DbSet<PRECLEARANCE_REQUEST> PRECLEARANCE_REQUESTS { get; set; }
        DbSet<EMS_ATTESTATION_MESSAGE> EMS_ATTESTATION_MESSAGES { get; set; }
        #endregion

        // Migration
        DbSet<MIG_MIGRATION_SCHEDULE> MIG_MIGRATION_SCHEDULES { get; set; }
        DbSet<MIG_MIGRATED_DATA> MIG_MIGRATED_DATAS { get; set; }

        #region Outcome Scenario
        DbSet<EMS_OUTCOME_SCENARIO> EMS_OUTCOME_SCENARIOS { get; set; }
        DbSet<EMS_SCENARIO_ADJUSTMENT> EMS_SCENARIO_ADJUSTMENTS { get; set; }
        DbSet<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINKS { get; set; }
        #endregion

        #region Carve-Out
        DbSet<EMS_CARVE_OUT> EMS_CARVE_OUTS { get; set; }
        DbSet<EMS_CARVE_OUT_VALUE_DETAIL> EMS_CARVE_OUT_VALUE_DETAILS { get; set; }
        DbSet<EMS_CARVE_OUT_ALLOCATION> EMS_CARVE_OUT_ALLOCATIONS { get; set; }
        #endregion

        DbSet<EMS_PROP_OPTION_GRANT_NEXT_NUM> EMS_PROP_OPTION_GRANT_NEXT_NUMS { get; set; }
        DbSet<EMS_PROP_PLAN_RESERVE_SHARES> EMS_PROP_PLAN_RESERVE_SHARES { get; set; }
        DbSet<EMS_PROP_PLAN_RESERVE_FACTOR> EMS_PROP_PLAN_RESERVE_FACTORS { get; set; }
        DbSet<EMS_PROP_PLAN_PROVISION> EMS_PROP_PLAN_PROVISIONS { get; set; }
        DbSet<EMS_PROP_PLAN_TERM_ACTION> EMS_PROP_PLAN_TERM_ACTIONS { get; set; }
        DbSet<EMS_REPORT_JSON_DATA> EMS_REPORT_JSON_DATA { get; set; }

        #region Investor View

        DbSet<INV_FIRM_COMPANY_LINK> INV_FIRM_COMPANY_LINKS { get; set; }

        #endregion

        #region Imports
        DbSet<IMP_ATTACHMENTS_STAGING> IMP_ATTACHMENTS_STAGINGS { get; set; }
        DbSet<IMP_UPLOAD_DOCUMENTS_STAGING> IMP_UPLOAD_DOCUMENTS_STAGINGS { get; set; }
        DbSet<IMP_LSSALES_STAGING> IMP_LSSALES_STAGINGS { get; set; }
        DbSet<IMP_PPT_CONTACTS_STAGING> IMP_PPT_CONTACTS_STAGINGS { get; set; }
        #endregion

        // brought over from IdentityDbContext
        int SaveChanges();
        Task<int> SaveChangesAsync();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        DbEntityEntry Entry(object entity);
        //OracleDbContext Database { get; }
        Database Database { get; }
        DbChangeTracker ChangeTracker { get; }

        void Dispose();

        // Get an abstraction for a sequence
        ISequence GetSequence(string sequenceName);

        // Get an abstraction for a database transaction
        IDbTransaction BeginTransaction();

        // Get an abstraction for a database transaction with a specific isolation level
        IDbTransaction BeginTransaction(IsolationLevel isolationLevel);
    }
}
