using Datadog.Trace.Annotations;
using EM.Entities.Accounting;
using EM.Entities.Accounting.Configurations;
using EM.Entities.Analytics;
using EM.Entities.Analytics.Configurations;
using EM.Entities.Audits;
using EM.Entities.Audits.Configurations;
using EM.Entities.Awards;
using EM.Entities.Awards.Configurations;
using EM.Entities.BatchStatus;
using EM.Entities.BatchStatus.Configurations;
using EM.Entities.Brokers;
using EM.Entities.Brokers.Configurations;
using EM.Entities.Communications;
using EM.Entities.Communications.Configurations;
using EM.Entities.Companies;
using EM.Entities.Companies.Configurations;
using EM.Entities.CompanyContacts;
using EM.Entities.CompanyContacts.Configurations;
using EM.Entities.Connectors;
using EM.Entities.Connectors.Configurations;
using EM.Entities.ContImp;
using EM.Entities.ContImp.Configurations;
using EM.Entities.CustomImports;
using EM.Entities.CustomImports.Configurations;
using EM.Entities.Datacube;
using EM.Entities.Datacube.Configuration;
using EM.Entities.Datasource;
using EM.Entities.Datasource.Configuration;
using EM.Entities.Documents;
using EM.Entities.Documents.Configurations;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.EquityHolderAttribute.Configurations;
using EM.Entities.EquityHolderAttributeMapping;
using EM.Entities.Equityholders;
using EM.Entities.Equityholders.Configurations;
using EM.Entities.ESPP;
using EM.Entities.ESPP.Configurations;
using EM.Entities.Exercises;
using EM.Entities.Exercises.Configurations;
using EM.Entities.Features;
using EM.Entities.Features.Configurations;
using EM.Entities.FieldLevelRestriction;
using EM.Entities.FieldLevelRestriction.Configuration;
using EM.Entities.Functions;
using EM.Entities.FxRates;
using EM.Entities.FxRates.Configurations;
using EM.Entities.GrantAttribute;
using EM.Entities.GrantAttribute.Configuration;
using EM.Entities.Home;
using EM.Entities.Home.Configurations;
using EM.Entities.Identity;
using EM.Entities.Importer;
using EM.Entities.Importer.Configurations;
using EM.Entities.Integrations;
using EM.Entities.Integrations.Configurations;
using EM.Entities.InvestorView;
using EM.Entities.InvestorView.Configurations;
using EM.Entities.LongShares;
using EM.Entities.LongShares.Configurations;
using EM.Entities.Lookups;
using EM.Entities.Lookups.Configurations;
using EM.Entities.Management;
using EM.Entities.Management.Configurations;
using EM.Entities.Menus;
using EM.Entities.Menus.Configurations;
using EM.Entities.Metrics;
using EM.Entities.Metrics.Configurations;
using EM.Entities.Migrations;
using EM.Entities.Migrations.Configurations;
using EM.Entities.Notifications;
using EM.Entities.Notifications.Configurations;
using EM.Entities.PartnerIntegration;
using EM.Entities.PartnerIntegration.Configurations;
using EM.Entities.Plans;
using EM.Entities.Plans.Configurations;
using EM.Entities.PourOver;
using EM.Entities.PourOver.Configuration;
using EM.Entities.Preclearance;
using EM.Entities.Preclearance.Configurations;
using EM.Entities.ReportRestriction;
using EM.Entities.ReportRestriction.Configurations;
using EM.Entities.Reports;
using EM.Entities.Reports.Configurations;
using EM.Entities.Reports.Logi;
using EM.Entities.Reports.Logi.Configurations;
using EM.Entities.SchemaProperties;
using EM.Entities.SchemaProperties.Configurations;
using EM.Entities.Section16;
using EM.Entities.Section16.Configurations;
using EM.Entities.Securities;
using EM.Entities.Securities.Configurations;
using EM.Entities.Taxes;
using EM.Entities.Taxes.Configurations;
using EM.Entities.Termination;
using EM.Entities.Termination.Configurations;
using EM.Entities.DeveloperOperations;
using EM.Entities.TokenStore;
using EM.Entities.TokenStore.Configurations;
using EM.Entities.TransactionAttribute;
using EM.Entities.TransactionAttribute.Configuration;
using EM.Entities.TransferAgent;
using EM.Entities.Users;
using EM.Entities.Users.Configurations;
using EM.Entities.Views;
using EM.Entities.Views.Configurations;
using EM.Entities.Workflow;
using EM.Entities.Workflow.Configurations;
using EntityFramework.Functions;
using Microsoft.AspNet.Identity.EntityFramework;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Entity;
using System.Diagnostics;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("EM.Tests")]
[assembly: InternalsVisibleTo("Newtonsoft.Json")]
[assembly: InternalsVisibleTo("DynamicProxyGenAssembly2")] // for unit tests
namespace EM.Entities
{

    /// <summary>
    /// Primary context to access Certent's Oracle database. When adding new entities, please follow the convention of 
    /// adding them to correct classification which makes things easier to find. You will need to create the entity class
    /// in the appropriate project folder and create a corresponding configuration file. The configuration file will be
    /// loaded inside of OnModelCreating. Your entity name should match the Oracle table name exactly. Also, please add
    /// xmldoc style comments to the top of your new entity class describing how it is typically used.
    /// 
    /// Important: We are inheriting from IdentityDbContext and NOT the usual DbContext. The only impact this has is on how
    /// EntityFramework ASP Identity is handled. No impact on the standard entity model and you shouldn't need to touch it.
    /// 
    /// Important: When creating mappings between entities (HasMany, HasOptional, etc), the ORDER OF PARAMETERS IS VERY IMPORTANT.
    /// It must match Oracle exactly. This can surprise you when you are working with composite keys (foreign or primary).
    /// 
    /// Important: If you add an entity, it won't be available unless you also update IOracleContext.cs
    /// 
    /// Author: Bill Sambrone
    /// </summary>
    public class OracleContext : IdentityDbContext, IOracleContext
    {

        //variables to set session information for audit history
        private int _sessionId;
        private int _companyId;
        private int _userId;
        private int _roleId;
        private string _ipAddress;

        protected virtual string DefaultSchema => ConfigurationManager.AppSettings["DefaultSchema"];

        // the name= is very important so Entity Framework won't try to create a new database if this is missing from app/web.config in the calling assembly.
        public OracleContext()
            : this("name=OracleContext")
        { }

        protected OracleContext(string nameOrConnectionString)
            : base(nameOrConnectionString)
        {
            // If you are READING large sets of data, you can turn this off for a speed boost. Do NOT turn this off if you there's a chance might do some DML.
            Configuration.AutoDetectChangesEnabled = true;

            // Turn this off ONLY if you plan on serializing an entity. There shouldn't be a scenario where you need to that.
            Configuration.LazyLoadingEnabled = true;
#if !DEBUG
            Database.Connection.StateChange += Connection_StateChange;
#endif

#if DEBUG
            Database.Log = s => Debug.WriteLine(s);
#endif
        }

        /// <summary>
        /// state change event to intercept open connection.
        /// add audit history info when available before every change
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        [Trace]
        private void Connection_StateChange(object sender, System.Data.StateChangeEventArgs e)
        {
            if (_sessionId == 0) return;
            if (e.CurrentState != System.Data.ConnectionState.Open) return;
            var connection = sender as DbConnection;
            if (connection == null) return;

            var sql = @"declare 
                          l_count integer;
                        begin
                          l_count := 0;
                          select count(1) into l_count from dba_context where namespace = 'CTX_SETAPPGLOBAL' and schema = user;
                          if l_count > 0 then
                            pkg_sysconappglobal.set_audit_context(p_sessionid => :p_sessionid, p_companyid => :p_companyid, p_userid => :p_userid, p_roleid => :p_roleid, p_ipaddress => :p_ipaddress);
                          end if;
                        end;";

            var p1 = new OracleParameter { ParameterName = "p_sessionid", Value = _sessionId };
            var p2 = new OracleParameter { ParameterName = "p_companyid", Value = _companyId };
            var p3 = new OracleParameter { ParameterName = "p_userid", Value = _userId };
            var p4 = new OracleParameter { ParameterName = "p_roleid", Value = _roleId };
            var p5 = new OracleParameter { ParameterName = "p_ipaddress", Value = _ipAddress };

            var command = connection.CreateCommand();
            command.CommandText = sql;
            command.CommandType = System.Data.CommandType.Text;
            command.Parameters.AddRange(new object[] { p1, p2, p3, p4, p5 });

            command.ExecuteNonQuery();

        }

        /// <summary>
        /// Used by OWIN as part of ASP Identity to generate a new context. Doesn't need to be used outside of OWIN generally.
        /// </summary>
        /// <returns></returns>
        [Trace]
        public static OracleContext Create()
        {
            return new OracleContext();
        }

        /// <summary>
        /// set session variables for audit history
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <param name="ipAddress"></param>
        [Trace]
        public void SetSession(int sessionId, int companyId, int userId, int roleId, string ipAddress)
        {
            _sessionId = sessionId;
            _companyId = companyId;
            _userId = userId;
            _roleId = roleId;
            _ipAddress = ipAddress;
        }

        public DbSet<TA_LETTER> TA_LETTERS { get; set; }
        public DbSet<TA_LETTER_TEMPLATE> TA_LETTER_TEMPLATES { get; set; }
        public DbSet<TA_LETTER_LOG> TA_LETTER_LOG { get; set; }

        public DbSet<EMS_RS_SHARE_DISTRIBUTION> EMS_RS_SHARE_DISTRIBUTION { get; set; }
        public DbSet<EMS_SHARE_DISTRIBUTION_TYPE> EMS_SHARE_DISTRIBUTION_TYPE { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ATTRIBUTE> EMS_EQUITYHOLDER_ATTRIBUTE { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING> EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY> EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_HISTORY { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA> EMS_EQUITYHOLDER_ATTRIBUTE_TRACKED_ENTITY_FUTURE_DATA { get; set; }

        public DbSet<EMS_GRANT_ATTRIBUTE> EMS_GRANT_ATTRIBUTE { get; set; }
        public DbSet<EMS_GRANT_ATTRIBUTE_OPTION_GRANT> EMS_GRANT_ATTRIBUTE_OPTION_GRANT { get; set; }
        public DbSet<EMS_GRANT_ATTRIBUTE_RS_AWARD> EMS_GRANT_ATTRIBUTE_RS_AWARD { get; set; }
        public DbSet<EMS_GRANT_ATTRIBUTE_DATATYPE> EMS_GRANT_ATTRIBUTE_DATATYPE { get; set; }
        public DbSet<EMS_GRANT_ATTRIBUTE_LIST_VALUE> EMS_GRANT_ATTRIBUTE_LIST_VALUE { get; set; }

        public DbSet<EMS_TRANSACTION_ATTRIBUTE> EMS_TRANSACTION_ATTRIBUTE { get; set; }
        public DbSet<EMS_TRANSACTION_ATTRIBUTE_DATATYPE> EMS_TRANSACTION_ATTRIBUTE_DATATYPE { get; set; }
        public DbSet<EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISE> EMS_TRANSACTION_ATTRIBUTE_OPTION_EXERCISES { get; set; }
        public DbSet<EMS_TRANSACTION_ATTRIBUTE_RS_EVENT> EMS_TRANSACTION_ATTRIBUTE_RS_EVENTS { get; set; }
        //public DbSet<EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASE> EMS_TRANSACTION_ATTRIBUTE_STOCK_REPURCHASES { get; set; }

        public DbSet<EMS_FISCAL_PERIOD> EMS_FISCAL_PERIOD { get; set; }
        public DbSet<EMS_VOLATILITY_RATE> EMS_VOLATILITY_RATES { get; set; }
        public DbSet<BS__EMS_VOLATILITY> BS__EMS_VOLATILITY { get; set; }
        public DbSet<EMS_PERFORMANCE_FLAG> EMS_PERFORMANCE_FLAGS { get; set; }
        public DbSet<EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_PERFORMANCE_EQUITYHOLDER_ATTRIBUTE_MAPPINGS { get; set; }
        public DbSet<EMS_CE_PERFORMANCE> EMS_CE_PERFORMANCES { get; set; }
        public DbSet<EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_EPF_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }
        public DbSet<EMS_OPTION_EXPECTED_LIFE> EMS_OPTION_EXPECTED_LIVES { get; set; }
        public DbSet<EMS_PEER_GROUP_VOL_CALC> EMS_PEER_GROUP_VOL_CALC { get; set; }
        public DbSet<EMS_PEER_GRP_CALC_TICKERS> EMS_PEER_GRP_CALC_TICKERS { get; set; }
        public DbSet<EMS_PEER_GROUP_PROFILE> EMS_PEER_GROUP_PROFILES { get; set; }
        public DbSet<EMS_PEER_GROUP_TICKER_PRICES> EMS_PEER_GROUP_TICKER_PRICES { get; set; }
        public DbSet<EMS_PEER_GROUP_TICKERS> EMS_PEER_GROUP_TICKERS { get; set; }
        public DbSet<BS__EMS_VESTING_SCHEDULE> BS__EMS_VESTING_SCHEDULES { get; set; }
        public DbSet<BS__EMS_VESTING_SCHED_SEGMENT> BS__EMS_VESTING_SCHED_SEGMENTS { get; set; }
        public DbSet<BS__EMS_VESTING_TEMPLATE> BS__EMS_VESTING_TEMPLATES { get; set; }
        public DbSet<BS__EMS_VESTING_TMPLT_SEGMENT> BS__EMS_VESTING_TMPLT_SEGMENTS { get; set; }
        public DbSet<EMS_PERF_SCHEDULE> EMS_PERF_SCHEDULES { get; set; }
        public DbSet<EMS_RS_PERFHYBRID_SCHEDULE> EMS_RS_PERFHYBRID_SCHEDULES { get; set; }
        public DbSet<EMS_PERF_SEGMENT_METRIC> EMS_PERF_SEGMENT_METRICS { get; set; }
        public DbSet<EMS_RECHARGE_ENTITY> EMS_RECHARGE_ENTITIES { get; set; }
        public DbSet<EMS_RECHARGE_EXER_MARKET_VAL> EMS_RECHARGE_EXER_MARKET_VAL { get; set; }
        public DbSet<EMS_RECHARGE_ALLOC_RULE> EMS_RECHARGE_ALLOC_RULE { get; set; }
        public DbSet<EMS_RECHARGE_COUNTRY_RULE> EMS_RECHARGE_COUNTRY_RULE { get; set; }
        public DbSet<EMS_TAXABLE_GAIN_RULE> EMS_TAXABLE_GAIN_RULE { get; set; }
        public DbSet<EMS_RE_BATCH_RPT> EMS_RE_BATCH_RPT { get; set; }

        // users
        #region Users
        public DbSet<BS__EMS_USER> BS__EMS_USERS { get; set; }
        public DbSet<BS__EMS_ROLE> BS__EMS_ROLES { get; set; }
        public DbSet<BS__EMS_USER_ROLE> BS__EMS_USER_ROLES { get; set; }
        public DbSet<BS__EMS_WEB_SITE_SESSION> BS__EMS_WEB_SITE_SESSIONS { get; set; }
        public DbSet<BS__EMS_USER_SECURITY_LEVEL> BS__EMS_USER_SECURITY_LEVELS { get; set; }
        public DbSet<BS__EMS_CONTACT_INFO> BS__EMS_CONTACT_INFO { get; set; }
        public DbSet<BS__EMS_WEB_SITE_SESSION_VAR> BS__EMS_WEB_SITE_SESSION_VARS { get; set; }
        public DbSet<EMS_WEB_SITE_TIMEOUT> EMS_WEB_SITE_TIMEOUTS { get; set; }
        public DbSet<EMS_WEB_SITE_HELP> EMS_WEB_SITE_HELP { get; set; }
        public DbSet<EMS_OAUTH_REFRESH_TOKEN> EMS_OAUTH_REFRESH_TOKENS { get; set; }
        public DbSet<EMS_SSO_COMMUNITY_USER> EMS_SSO_COMMUNITY_USERS { get; set; }
        public DbSet<EMS_SSO_MAP> EMS_SSO_MAPS { get; set; }
        public DbSet<EMS_DNS_RESERVED_NAME> EMS_DNS_RESERVED_NAMES { get; set; }
        public DbSet<BS__EMS_WEB_SITE_SESSION_DATA> BS__EMS_WEB_SITE_SESSION_DATA { get; set; }
        public DbSet<EMS_WEB_SITE_LOG> EMS_WEB_SITE_LOGS { get; set; }
        public DbSet<EMS_USER_AT_LARGE> EMS_USER_AT_LARGE { get; set; }
        public DbSet<BS__EMS_USER_PASSWORDS> BS__EMS_USER_PASSWORDS { get; set; }
        public DbSet<EMS_CERTENT_INTERNAL_USER> EMS_CERTENT_INTERNAL_USERS { get; set; }
        public DbSet<EMS_VIEW_ROUTE_SECURITY> EMS_VIEW_ROUTE_SECURITY { get; set; }
        public DbSet<LOGI_EMS_USER_MAPPING> LOGI_EMS_USER_MAPPING { get; set; }
        public DbSet<LOGI_EMS_ROLE_GROUP_MAPPING> LOGI_EMS_ROLE_GROUP_MAPPING { get; set; }
        public DbSet<LOGI_EMS_DATASOURCE_MAPPING> LOGI_EMS_DATASOURCE_MAPPING { get; set; }
        public DbSet<EMS_DATASOURCE> EMS_DATASOURCE { get; set; }
        public DbSet<EMS_DATACUBE> EMS_DATACUBE { get; set; }
        public DbSet<LOGI_EMS_DATACUBE_MAPPING> LOGI_EMS_DATACUBE_MAPPING { get; set; }
        public DbSet<EMS_GLOBAL_CACHE> EMS_GLOBAL_CACHE { get; set; }

        #endregion

        // menus
        #region Menus
        public DbSet<BS__EMS_ROLE_MENU_ITEM> BS__EMS_ROLE_MENU_ITEMS { get; set; }
        public DbSet<BS__EMS_MENU_ITEM> BS__EMS_MENU_ITEMS { get; set; }
        public DbSet<BS__EMS_MENU_ITEM_SECURITY> BS__EMS_MENU_ITEM_SECURITY { get; set; }
        public DbSet<BS__EMS_SECURITY_LEVEL> BS__EMS_SECURITY_LEVELS { get; set; }
        public DbSet<EMS_APP_DEPLOYMENT> EMS_APP_DEPLOYMENTS { get; set; }
        public DbSet<EMS_SCHEMA_PROPERTY> EMS_SCHEMA_PROPERTIES { get; set; }
        public DbSet<EMS_API_ROUTE_SECURITY> EMS_API_ROUTE_SECURITY { get; set; }
        #endregion

        // management
        #region Management
        public DbSet<EASIMGT_PRODUCT_ITEM> EASIMGT_PRODUCT_ITEMS { get; set; }
        public DbSet<EASIMGT_COMPANY_PRODUCT> EASIMGT_COMPANY_PRODUCTS { get; set; }
        public DbSet<EASIMGT_BROKER_REP> EASIMGT_BROKER_REPS { get; set; }
        public DbSet<EASIMGT_COMPANY_SALESREP> EASIMGT_COMPANY_SALESREPS { get; set; }
        public DbSet<EASIMGT_SALESREP_PROD_COMRATE> EASIMGT_SALESREP_PROD_COMRATES { get; set; }
        public DbSet<EASIMGT_INVOICE_HEADER> EASIMGT_INVOICE_HEADERS { get; set; }
        public DbSet<EASIMGT_INVOICE_DETAIL> EASIMGT_INVOICE_DETAILS { get; set; }
        public DbSet<EASIMGT_COMPANY_TYPE> EASIMGT_COMPANY_TYPES { get; set; }
        public DbSet<EASIMGT_COMPANY_BILLING_EVENT> EASIMGT_COMPANY_BILLING_EVENTS { get; set; }
        #endregion

        // broker
        #region Broker
        public DbSet<EMS_AUTOEXSVC> EMS_AUTOEXSVC { get; set; }
        public DbSet<EMS_AUTOEX_UPLOAD_ERROR> EMS_AUTOEX_UPLOAD_ERRORS { get; set; }
        public DbSet<EMS_AUTOEX_COMPANY_LIST> EMS_AUTOEX_COMPANY_LISTS { get; set; }
        public DbSet<EMS_AUTOEX_COMPANY_FILTER> EMS_AUTOEX_COMPANY_FILTERS { get; set; }
        public DbSet<EMS_SCHEDULE> EMS_SCHEDULES { get; set; }
        public DbSet<EMS_BROKER_INTERFACE_LIST> EMS_BROKER_INTERFACE_LISTS { get; set; }
        public DbSet<EMS_COMPANY_BROKER_INTERFACE> EMS_COMPANY_BROKER_INTERFACES { get; set; }
        public DbSet<IMP_MASTERINPUT> IMP_MASTERINPUTS { get; set; }
        public DbSet<IMP_DELIMITER_VALIDATION> IMP_DELIMITER_VALIDATIONS { get; set; }
        public DbSet<IMP_DETAILINPUT> IMP_DETAILINPUTS { get; set; }
        public DbSet<EMS_AUTOEX_COMPANY_CONFIG> EMS_AUTOEX_COMPANY_CONFIGS { get; set; }
        public DbSet<EMS_STOCK_EXCHANGE> EMS_STOCK_EXCHANGES { get; set; }
        public DbSet<EMS_STOCK_EXCHANGE_TICKERS> EMS_STOCK_EXCHANGE_TICKERS { get; set; }
        public DbSet<EMS_EXCHANGE_HOLIDAY> EMS_EXCHANGE_HOLIDAYS { get; set; }
        public DbSet<EMS_BANK_HOLIDAY> EMS_BANK_HOLIDAYS { get; set; }
        public DbSet<EMS_COMP_BROKER_REL_SETTING> EMS_COMP_BROKER_REL_SETTINGS { get; set; }
        public DbSet<EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD> EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD { get; set; }
        public DbSet<EMS_BROKER_PART_GROUP> EMS_BROKER_PART_GROUPS { get; set; }
        public DbSet<EMS_BROKER_SPRTD_DIST_METHOD> EMS_BROKER_SPRTD_DIST_METHODS { get; set; }
        public DbSet<EMS_BROKER_SPRTD_TRANS_TYPE> EMS_BROKER_SPRTD_TRANS_TYPES { get; set; }
        public DbSet<EMS_BROKER_TRANS_TYPE> EMS_BROKER_TRANS_TYPES { get; set; }
        public DbSet<EMS_FIX_BROKER_SESSION> EMS_FIX_BROKER_SESSIONS { get; set; }
        public DbSet<EMS_BROKER> EMS_BROKERS { get; set; }
        public DbSet<EMS_BROKER_ONLINE_TEXT> EMS_BROKER_ONLINE_TEXT { get; set; }
        public DbSet<EMS_BROKER_FIX_TAG> EMS_BROKER_FIX_TAGS { get; set; }
        public DbSet<EMS_COMPANY_BROKER> EMS_COMPANY_BROKERS { get; set; }
        public DbSet<EMS_TIER_SCHEDULE_TYPE> EMS_TIER_SCHEDULE_TYPES { get; set; }
        public DbSet<EMS_COMPANY_BROKER_TIER> EMS_COMPANY_BROKER_TIERS { get; set; }
        public DbSet<EMS_TIER_SCHEDULE> EMS_TIER_SCHEDULES { get; set; }
        public DbSet<EMS_BROKER_DIST_METHOD> EMS_BROKER_DIST_METHODS { get; set; }
        public DbSet<EMS_BROKER_SUPPORT> EMS_BROKER_SUPPORTS { get; set; }
        public DbSet<EMS_COMPANY_BROKER_FEE> EMS_COMPANY_BROKER_FEES { get; set; }
        public DbSet<EMS_BROKER_FEE> EMS_BROKER_FEES { get; set; }
        public DbSet<EMS_TRANSFER_QUEUE> EMS_TRANSFER_QUEUE { get; set; }
        public DbSet<EMS_TRANSFER_EDIT_QUEUE> EMS_TRANSFER_EDIT_QUEUE { get; set; }
        public DbSet<EMS_TRANSFER_QUEUE_STATE> EMS_TRANSFER_QUEUE_STATE { get; set; }
        public DbSet<EMS_TRANSFER_EVENT_LOG> EMS_TRANSFER_EVENT_LOGS { get; set; }
        public DbSet<EMS_EVENT_STATUS> EMS_EVENT_STATUS { get; set; }
        public DbSet<EMS_EVENT_TYPE> EMS_EVENT_TYPES { get; set; }
        public DbSet<EMS_BROKER_VALIDATION_ERROR> EMS_BROKER_VALIDATION_ERRORS { get; set; }
        public DbSet<EMS_BROKER_VALIDATION_KEYNAME> EMS_BROKER_VALIDATION_KEYNAME { get; set; }
        public DbSet<EMS_CONNECTOR_VALIDATION_ERROR> EMS_CONNECTOR_VALIDATION_ERRORS { get; set; }
        public DbSet<EMS_CONNECTOR_COMPANY_FILE> EMS_CONNECTOR_COMPANY_FILES { get; set; }
        public DbSet<EMS_CONNECTOR_COMPANY_APPROVE> EMS_CONNECTOR_COMPANY_APPROVE { get; set; }
        public DbSet<EMS_CONNECTOR_FILE> EMS_CONNECTOR_FILES { get; set; }
        public DbSet<EMS_CONNECTOR_FILE_TYPE> EMS_CONNECTOR_FILE_TYPES { get; set; }
        public DbSet<EMS_CONNECTOR_FILE_DATATYPE> EMS_CONNECTOR_FILE_DATATYPES { get; set; }
        public DbSet<EMS_CONNECTOR_CACHE> EMS_CONNECTOR_CACHE { get; set; }
        public DbSet<EMS_CONNECTOR_FILE_DEPENDENCY> EMS_CONNECTOR_FILE_DEPENDENCY { get; set; }
        public DbSet<EMS_CONNECTOR> EMS_CONNECTORS { get; set; }
        public DbSet<EMS_CONNECTOR_PROPERTY> EMS_CONNECTOR_PROPERTY { get; set; }
        public DbSet<EMS_CONNECTOR_COMPANY> EMS_CONNECTOR_COMPANY { get; set; }
        public DbSet<EMS_CONNECTOR_TYPE> EMS_CONNECTOR_TYPES { get; set; }
        public DbSet<EMS_CONNECTOR_INTERFACE_TYPE> EMS_CONNECTOR_INTERFACE_TYPES { get; set; }
        public DbSet<EMS_CONNECTOR_RELATIONSHIP> EMS_CONNECTOR_RELATIONSHIPS { get; set; }
        public DbSet<CDI_CACHE_CONTROL> CDI_CACHE_CONTROL { get; set; }
        public DbSet<CDI_CACHE_TABLE> CDI_CACHE_TABLE { get; set; }
        #endregion

        // company
        #region Company
        public DbSet<BS__EMS_COMPANY> BS__EMS_COMPANIES { get; set; }
        public DbSet<BS__EMS_COMPANY_ROLE> BS__EMS_COMPANY_ROLES { get; set; }
        public DbSet<BS__EMS_COMPANY_ROLE_USER> BS__EMS_COMPANY_ROLE_USERS { get; set; }
        public DbSet<BS__COMPANY_LOOKUP_CATEGORY> BS__COMPANY_LOOKUP_CATEGORIES { get; set; }
        public DbSet<EMS_COMPANY_CURRENCY> EMS_COMPANY_CURRENCIES { get; set; }
        public DbSet<EMS_COMPANY_EXTENDED> EMS_COMPANY_EXTENDED { get; set; }
        public DbSet<EMS_COMPANY_CONTACT> EMS_COMPANY_CONTACTS { get; set; }
        public DbSet<EMS_ONLINE_TEXT_PURPOSE> EMS_ONLINE_TEXT_PURPOSES { get; set; }
        public DbSet<EMS_LIMIT_ORDER_CHANGE_TYPE> EMS_LIMIT_ORDER_CHANGE_TYPES { get; set; }
        public DbSet<EMS_TAX_ENTITY> EMS_TAX_ENTITIES { get; set; }
        public DbSet<EMS_TAX_ENTITY_RATE> EMS_TAX_ENTITY_RATES { get; set; }
        public DbSet<EMS_ALLOWABLE_LOGIN_IP_ADDR> EMS_ALLOWABLE_LOGIN_IP_ADDR { get; set; }
        public DbSet<EMS_COMPANY_AUTH_USER> EMS_COMPANY_AUTH_USERS { get; set; }
        public DbSet<EMS_COMPANY_AUTH> EMS_COMPANY_AUTH { get; set; }
        public DbSet<EMS_COMPANY_PRICE_FEED_CONFIG> EMS_COMPANY_PRICE_FEED_CONFIGS { get; set; }
        public DbSet<EMS_SSO_PROVIDER> EMS_SSO_PROVIDERS { get; set; }
        public DbSet<EMS_SSO_PRIVATE_CERTIFICATE> EMS_SSO_PRIVATE_CERTIFICATES { get; set; }
        public DbSet<EMS_SSO_FEDERATIONID_MAP> EMS_SSO_FEDERATIONID_MAP { get; set; }
        public DbSet<EMS_SORT_BUCKETS> EMS_SORT_BUCKETS { get; set; }
        public DbSet<EMS_COMPANY_FILE_DATA> EMS_COMPANY_FILE_DATA { get; set; }
        public DbSet<EMS_COMPANY_FILE> EMS_COMPANY_FILES { get; set; }
        public DbSet<EMS_COMPANY_CLONED> EMS_COMPANY_CLONED { get; set; }
        public DbSet<EMS_COMPANY_ENCRYPTIONKEYS> EMS_COMPANY_ENCRYPTIONKEYS { get; set; }
        public DbSet<EMS_COMPANY_EXTRACTS> EMS_COMPANY_EXTRACTS { get; set; }
        public DbSet<EMS_COMPANY_SOFT_DELETES> EMS_COMPANY_SOFT_DELETES { get; set; }
        public DbSet<EMS_DEL_SUPPLEMENTAL_OVERRIDES> EMS_DEL_SUPPLEMENTAL_OVERRIDES { get; set; }
        public DbSet<EMS_DOCUMENT_IMAGE> EMS_DOCUMENT_IMAGES { get; set; }
        public DbSet<EMS_PRICE_FEED_ERROR_LOG> EMS_PRICE_FEED_ERROR_LOGS { get; set; }
        public DbSet<EMS_VENDOR_COMPANY> EMS_VENDOR_COMPANY { get; set; }
        public DbSet<EMS_VENDOR_SERVICE> EMS_VENDOR_SERVICES { get; set; }
        public DbSet<EMS_COMPANY_FILE_TYPE> EMS_COMPANY_FILE_TYPES { get; set; }
        public DbSet<EMS_SSO_TOKEN_TRACKING> EMS_SSO_TOKEN_TRACKING { get; set; }
        public DbSet<BS__EMS_WEB_SITE_SESSION_SSO> BS__EMS_WEB_SITE_SESSION_SSO { get; set; }
        public DbSet<EMS_PARTICIPANT_HOME_PAGE_MSG> EMS_PARTICIPANT_HOME_PAGE_MSGS { get; set; }
        public DbSet<EMS_COMPANY_FILE_FILTER> EMS_COMPANY_FILE_FILTERS { get; set; }
        public DbSet<BS__EMS_COMPANY_GRANT_NEXT_NUM> BS__EMS_COMPANY_GRANT_NEXT_NUMS { get; set; }
        #endregion

        // communication
        #region Communication
        public DbSet<EMS_DOCUMENT_MERGE_SQL> EMS_DOCUMENT_MERGE_SQL { get; set; }
        public DbSet<EMS_DOCUMENT_MERGE_FIELDS> EMS_DOCUMENT_MERGE_FIELDS { get; set; }
        #endregion

        // awards
        #region Awards
        public DbSet<BS__EMS_SAR> BS__EMS_SARS { get; set; }
        public DbSet<BS__EMS_OPTION_GRANT> BS__EMS_OPTION_GRANTS { get; set; }
        public DbSet<BS__EMS_WARRANT> BS__EMS_WARRANTS { get; set; }
        public DbSet<BS__EMS_OPTION_GRANT_NEXT_NUM> BS__EMS_OPTION_GRANT_NEXT_NUMS { get; set; }
        public DbSet<EMS_RS_TAX_PMNT_METHOD> EMS_RS_TAX_PMNT_METHODS { get; set; }
        public DbSet<EMS_PROP_RS_TAX_PMNT_METHOD> EMS_PROP_RS_TAX_PMNT_METHODS { get; set; }
        public DbSet<EMS_TAX_PAYMENT_METHOD_TYPE> EMS_TAX_PAYMENT_METHOD_TYPES { get; set; }
        public DbSet<EMS_TRANSACTION_TYPE> EMS_TRANSACTION_TYPES { get; set; }
        public DbSet<EMS_RS_AWARD> EMS_RS_AWARDS { get; set; }
        public DbSet<EMS_AWARD_TYPE> EMS_AWARD_TYPES { get; set; }

        #endregion

        // Restrictions
        #region Restrictions
        public DbSet<EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE> EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE { get; set; }
        public DbSet<EMS_LOGIDATACUBE_MASK_FOLDER_DATA> EMS_LOGIDATACUBE_MASK_FOLDER_DATA { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_ENTITY> EMS_EQUITYHOLDER_MASK_ENTITY { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_FIELD> EMS_EQUITYHOLDER_MASK_FIELD { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_FIELD_VALUE> EMS_EQUITYHOLDER_MASK_FIELD_VALUE { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_GROUP> EMS_EQUITYHOLDER_MASK_GROUP { get; set; }
        public DbSet<EMS_MASK_GROUP_API_ROUTE_MAPPING> EMS_MASK_GROUP_API_ROUTE_MAPPING { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_GROUP_VALUE> EMS_EQUITYHOLDER_MASK_GROUP_VALUE { get; set; }
        public DbSet<EMS_EQUITYHOLDER_MASK_USER_MAPPING> EMS_EQUITYHOLDER_MASK_USER_MAPPING { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FILTERS> EMS_EQUITYHOLDER_FILTERS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE> EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUES { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FILTER_FIELD_VALUE> EMS_EQUITYHOLDER_FILTER_FIELD_VALUES { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FILTER_FIELD> EMS_EQUITYHOLDER_FILTER_FIELDS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FILTER_USER_MAPPING> EMS_EQUITYHOLDER_FILTER_USER_MAPPINGS { get; set; }
        #endregion

        public DbSet<EMS_AWARD> EMS_AWARDS { get; set; }
        public DbSet<EMS_AWARD_LOAN> EMS_AWARD_LOANS { get; set; }
        public DbSet<BS__EMS_NQSO_STATE_LIMITATIONS> BS__EMS_NQSO_STATE_LIMITATIONS { get; set; }
        public DbSet<EMS_OPTION_TRANSFER> EMS_OPTION_TRANSFERS { get; set; }
        public DbSet<EMS_AWARDTYPE_TRNXTYPE> EMS_AWARDTYPE_TRNXTYPES { get; set; }
        public DbSet<EMS_RS_AWARD_TX_PMNT_METHOD> EMS_RS_AWARD_TX_PMNT_METHODS { get; set; }
        public DbSet<EMS_RS_AWARD_CANCELLATION> EMS_RS_AWARD_CANCELLATIONS { get; set; }
        public DbSet<EMS_STOCK_REPURCHASE> EMS_STOCK_REPURCHASES { get; set; }
        public DbSet<EMS_RS_AWARD_BANKING> EMS_RS_AWARD_BANKING { get; set; }
        public DbSet<EMS_ISO_DD> EMS_ISO_DD { get; set; }
        public DbSet<EMS_LOAN> EMS_LOANS { get; set; }
        public DbSet<EMS_LOAN_WINDOW> EMS_LOAN_WINDOWS { get; set; }
        public DbSet<EMS_LOAN_WINDOW_INTEREST_RATE> EMS_LOAN_WINDOW_INTEREST_RATES { get; set; }
        public DbSet<EMS_GRANT_TRANSFER> EMS_GRANT_TRANSFERS { get; set; }
        public DbSet<EMS_TRANSFER_VESTING_SEGMENTS> EMS_TRANSFER_VESTING_SEGMENTS { get; set; }
        public DbSet<EMS_LOAN_PAYMENT> EMS_LOAN_PAYMENTS { get; set; }
        public DbSet<EMS_FVO_FROM_AWARDS_FILE> EMS_FVO_FROM_AWARDS_FILES { get; set; }
        public DbSet<EMS_GRANT_DOCUMENT> EMS_GRANT_DOCUMENTS { get; set; }
        public DbSet<EMS_AWARD_GRANT_CODE> EMS_AWARD_GRANT_CODES { get; set; }
        public DbSet<EMS_CONNECTOR_KEYNAME> EMS_CONNECTOR_KEYNAMES { get; set; }
        public DbSet<EMS_CONNECTOR_KEY> EMS_CONNECTOR_KEYS { get; set; }
        public DbSet<EMS_CONNECTOR_AWARD_PROP> EMS_CONNECTOR_AWARD_PROPS { get; set; }
        public DbSet<EMS_CONNECTOR_GRANT_PROP> EMS_CONNECTOR_GRANT_PROPS { get; set; }
        public DbSet<EMS_CONNECTOR_EQHOLDER_PROP> EMS_CONNECTOR_EQHOLDER_PROP { get; set; }
        public DbSet<EMS_CONNECTOR_COMPANY_PROP> EMS_CONNECTOR_COMPANY_PROP { get; set; }
        public DbSet<EMS_AWARD_LABEL> EMS_AWARD_LABELS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_FICA_TAX_AWARDS> EMS_EQUITYHOLDER_FICA_TAX_AWARDS { get; set; }
        public DbSet<EMS_OPTION_FAIR_VALUE_DETAILS> EMS_OPTION_FAIR_VALUE_DETAILS { get; set; }
        public DbSet<EMS_OPTION_CANCELLATION> EMS_OPTION_CANCELLATIONS { get; set; }
        public DbSet<EMS_OPT_EXP_OVR> EMS_OPT_EXP_OVR { get; set; }
        public DbSet<EMS_OPT_TERM_OVR> EMS_OPT_TERM_OVR { get; set; }
        public DbSet<EMS_OPTION_GRANT_PARAMETER> EMS_OPTION_GRANT_PARAMETERS { get; set; }
        public DbSet<EMS_OPTION_TERM_ACTION> EMS_OPTION_TERM_ACTIONS { get; set; }
        public DbSet<EMS_OPTION_DTA_BALANCE> EMS_OPTION_DTA_BALANCE { get; set; }
        public DbSet<EMS_RS_AWARD_RELEASED> EMS_RS_AWARD_RELEASED { get; set; }
        public DbSet<EMS_RS_AWARD_PARAMETER> EMS_RS_AWARD_PARAMETERS { get; set; }
        public DbSet<EMS_RSU_DEFERRAL> EMS_RSU_DEFERRALS { get; set; }
        public DbSet<EMS_RS_EXP_OVR> EMS_RS_EXP_OVR { get; set; }
        public DbSet<EMS_RS_TERM_OVR> EMS_RS_TERM_OVR { get; set; }
        public DbSet<EMS_RS_FAIR_VALUE_DETAILS> EMS_RS_FAIR_VALUE_DETAILS { get; set; }
        public DbSet<EMS_RS_AWARD_TERM_ACTION> EMS_RS_AWARD_TERM_ACTIONS { get; set; }
        public DbSet<EMS_RS_DTA_BALANCE> EMS_RS_DTA_BALANCE { get; set; }
        public DbSet<EMS_PERFORMANCE_AWARD_TYPE> EMS_PERFORMANCE_AWARD_TYPES { get; set; }
        public DbSet<EMS_PERFORMANCE_TREATMENT_TYPE> EMS_PERFORMANCE_TREATMENT_TYPES { get; set; }
        public DbSet<EMS_PLAN_AWARD_TYPE> EMS_PLAN_AWARD_TYPES { get; set; }
        public DbSet<EMS_SERVICE_PERIOD_OVERRIDE> EMS_SERVICE_PERIOD_OVERRIDES { get; set; }

        // securities
        #region Securities
        public DbSet<BS__EMS_SECURITIES> BS__EMS_SECURITIES { get; set; }
        public DbSet<EMS_PROPOSED_SECURITIES> EMS_PROPOSED_SECURITIES { get; set; }
        public DbSet<BS__EMS_SECURITY_SCHEDULE> BS__EMS_SECURITY_SCHEDULE { get; set; }
        public DbSet<EMS_PROPOSED_SECURITY_SCHEDULE> EMS_PROPOSED_SECURITY_SCHEDULES { get; set; }
        public DbSet<BS__EMS_SECURITIES_AUTH_SHARES> BS__EMS_SECURITIES_AUTH_SHARES { get; set; }
        public DbSet<EMS_PROPOSED_SECURITY_AUTH_SHARES> EMS_PROPOSED_SECURITY_AUTH_SHARES { get; set; }
        public DbSet<BS__EMS_SECURITY_ISSUE> BS__EMS_SECURITY_ISSUES { get; set; }
        public DbSet<BS__EMS_SECURITY_MARKET_PRICE> BS__EMS_SECURITY_MARKET_PRICES { get; set; }
        public DbSet<BS__EMS_SECURITY_SPLIT> BS__EMS_SECURITY_SPLITS { get; set; }
        public DbSet<BS__EMS_BLACKOUT_PERIOD> BS__EMS_BLACKOUT_PERIODS { get; set; }
        public DbSet<EMS_BLACKOUT_PERIOD> EMS_BLACKOUT_PERIODS { get; set; }
        public DbSet<EMS_BLACKOUT_PERIOD_CATEGORIES> EMS_BLACKOUT_PERIOD_CATEGORIES { get; set; }
        public DbSet<EMS_BLACKOUT_PERIOD_ELECTION> EMS_BLACKOUT_PERIOD_ELECTIONS { get; set; }
        public DbSet<BS__EMS_DIVIDEND> BS__EMS_DIVIDENDS { get; set; }
        public DbSet<EMS_DIVIDEND> EMS_DIVIDENDS { get; set; }
        public DbSet<EMS_DIVIDEND_TRANSACT> EMS_DIVIDEND_TRANSACTS { get; set; }
        #endregion

        // exercises
        #region Exercises
        public DbSet<EMS_EXERCISE_ORDER_CANC_REASON> EMS_EXERCISE_ORDER_CANC_REASONS { get; set; }
        public DbSet<EMS_EXERCISE_ACTION> EMS_EXERCISE_ACTIONS { get; set; }
        public DbSet<EMS_EXERCISE_ACTION_TYPE> EMS_EXERCISE_ACTION_TYPES { get; set; }
        public DbSet<EMS_EXERCISE_COST_TYPE> EMS_EXERCISE_COST_TYPES { get; set; }
        public DbSet<EMS_EXERCISE_COST> EMS_EXERCISE_COSTS { get; set; }
        public DbSet<EMS_EXERCISE_PARAMETER> EMS_EXERCISE_PARAMETERS { get; set; }
        public DbSet<BS__EMS_STOCK_OPTION_EXERCISE> BS__EMS_STOCK_OPTION_EXERCISES { get; set; }
        public DbSet<BS__EMS_SAR_EXERCISE> BS__EMS_SAR_EXERCISES { get; set; }
        public DbSet<EMS_LOAN_EXERCISE> EMS_LOAN_EXERCISES { get; set; }
        public DbSet<EMS_TRANSACTION> EMS_TRANSACTIONS { get; set; }
        public DbSet<BS__EMS_STOCK_OPT_EXER_NXT_NUM> BS__EMS_STOCK_OPT_EXER_NXT_NUM { get; set; }
        public DbSet<EMS_ORDER> EMS_ORDERS { get; set; }
        public DbSet<EMS_ORDER_NEXT_NUM> EMS_ORDER_NEXT_NUM { get; set; }
        public DbSet<EMS_ORDER_TYPE> EMS_ORDER_TYPES { get; set; }
        public DbSet<EMS_FIX_ORDER> EMS_FIX_ORDERS { get; set; }
        public DbSet<EMS_FIX_ORDER_LOG> EMS_FIX_ORDER_LOG { get; set; }
        public DbSet<EMS_EXERCISE_TRANSACTION> EMS_EXERCISE_TRANSACTIONS { get; set; }
        #endregion

        // plans
        #region Plans
        public DbSet<EMS_LTEIP_PLAN> EMS_LTEIP_PLANS { get; set; }
        public DbSet<EMS_LTEIP_PERF_PERIOD> EMS_LTEIP_PERF_PERIODS { get; set; }
        public DbSet<EMS_LTEIP_PLAN_PAYOUT> EMS_LTEIP_PLAN_PAYOUTS { get; set; }
        public DbSet<EMS_LTEIP_AWARD_PAYOUT> EMS_LTEIP_AWARD_PAYOUTS { get; set; }
        public DbSet<EMS_LTEIP_AWARD> EMS_LTEIP_AWARDS { get; set; }
        public DbSet<EMS_PLAN> EMS_PLANS { get; set; }
        public DbSet<EMS_PSU_PLAN_PARAMETERS> EMS_PSU_PLAN_PARAMETERS { get; set; }
        public DbSet<BS__EMS_STOCK_OPTION_PLAN> BS__EMS_STOCK_OPTION_PLANS { get; set; }
        public DbSet<EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS> EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS { get; set; }
        public DbSet<EMS_PROPOSED_PLAN> EMS_PROPOSED_PLANS { get; set; }
        public DbSet<BS__EMS_PLAN_RESERVE_SHARES> BS__EMS_PLAN_RESERVE_SHARES { get; set; }
        public DbSet<BS__EMS_RESTRICTION_EXEMPTED> BS__EMS_RESTRICTION_EXEMPTED { get; set; }
        public DbSet<BS__EMS_STK_OPT_PLAN_PROVISION> BS__EMS_STK_OPT_PLAN_PROVISIONS { get; set; }
        public DbSet<EMS_PLAN_PAYMENT_METHOD> EMS_PLAN_PAYMENT_METHODS { get; set; }
        public DbSet<EMS_PROP_PLAN_PAYMENT_METHOD> EMS_PROP_PLAN_PAYMENT_METHODS { get; set; }
        public DbSet<EMS_PAYMENT_METHOD> EMS_PAYMENT_METHODS { get; set; }
        public DbSet<EMS_ROUNDING> EMS_ROUNDINGS { get; set; }
        public DbSet<EMS_ROUNDING_PURPOSE> EMS_ROUNDING_PURPOSES { get; set; }
        public DbSet<EMS_PLAN_TERM_ACTION> EMS_PLAN_TERM_ACTIONS { get; set; }
        public DbSet<EMS_PLAN_RESERVE_FACTOR> EMS_PLAN_RESERVE_FACTORS { get; set; }
        public DbSet<EMS_TRANCHE_ACCELERATION> EMS_TRANCHE_ACCELERATIONS { get; set; }
        public DbSet<EMS_PLAN_FMV_DEFINITION_TYPE> EMS_PLAN_FMV_DEFINITION_TYPES { get; set; }
        public DbSet<EMS_PLAN_FMV_DEFINITION> EMS_PLAN_FMV_DEFINITIONS { get; set; }
        public DbSet<EMS_PLAN_DIV_EQUIV> EMS_PLAN_DIV_EQUIV { get; set; }
        public DbSet<EMS_PERF_SCHEDULE_2_PLAN> EMS_PERF_SCHEDULE_2_PLANS { get; set; }
        public DbSet<EMS_DIV_EQUIV_PAYMENT> EMS_DIV_EQUIV_PAYMENTS { get; set; }
        public DbSet<EMS_DIV_EQUIVALENTS> EMS_DIV_EQUIVALENTS { get; set; }
        public DbSet<EMS_DEU_CANCELLATION> EMS_DEU_CANCELLATIONS { get; set; }
        public DbSet<EMS_FORFEITURE_EXP_PERCENTAGE> EMS_FORFEITURE_EXP_PERCENTAGES { get; set; }
        public DbSet<EMS_ANALYTICS_PERFORMANCE_FACTOR> EMS_ANALYTICS_PERFORMANCE_FACTORS { get; set; }
        public DbSet<EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_APF_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }
        public DbSet<EMS_EXPECTED_VEST_FACTOR> EMS_EXPECTED_VEST_FACTORS { get; set; }
        public DbSet<EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING> EMS_EVF_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }
        public DbSet<EMS_OPTION_GRANT_BROKER_CODES> EMS_OPTION_GRANT_BROKER_CODES { get; set; }
        public DbSet<EMS_RS_AWARD_BROKER_CODES> EMS_RS_AWARD_BROKER_CODES { get; set; }

        public DbSet<EMS_PROP_OPTION_GRANT_NEXT_NUM> EMS_PROP_OPTION_GRANT_NEXT_NUMS { get; set; }
        public DbSet<EMS_PROP_PLAN_RESERVE_SHARES> EMS_PROP_PLAN_RESERVE_SHARES { get; set; }
        public DbSet<EMS_PROP_PLAN_RESERVE_FACTOR> EMS_PROP_PLAN_RESERVE_FACTORS { get; set; }
        public DbSet<EMS_PROP_PLAN_PROVISION> EMS_PROP_PLAN_PROVISIONS { get; set; }
        public DbSet<EMS_PROP_PLAN_TERM_ACTION> EMS_PROP_PLAN_TERM_ACTIONS { get; set; }

        #endregion

        // equityholders
        #region Equityholders
        public DbSet<EMS_EQUITYHOLDER> EMS_EQUITYHOLDERS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_ADVISOR> EMS_EQUITYHOLDER_ADVISORS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_DATA> EMS_EQUITYHOLDER_DATA { get; set; }
        public DbSet<EMS_EQUITYHOLDER_CONTACT> EMS_EQUITYHOLDER_CONTACTS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_LOCATION> EMS_EQUITYHOLDER_LOCATIONS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_LOOKUP_CATEG> EMS_EQUITYHOLDER_LOOKUP_CATEG { get; set; }
        public DbSet<EMS_PARTICIPANT_ADVISOR> EMS_PARTICIPANT_ADVISORS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_TAX_ENTITY> EMS_EQUITYHOLDER_TAX_ENTITIES { get; set; }
        public DbSet<EMS_EQUITYHOLDER_GROUP> EMS_EQUITYHOLDER_GROUPS { get; set; }
        public DbSet<EMS_EQUITYHOLDER_GROUP_MEMBER> EMS_EQUITYHOLDER_GROUP_MEMBERS { get; set; }
        public DbSet<EMS_EQH_COST_SHARING> EMS_EQH_COST_SHARING { get; set; }
        public DbSet<EMS_PARTICIPANT_DOCUMENT> EMS_PARTICIPANT_DOCUMENTS { get; set; }
        public DbSet<EMS_PARTICIPANT_DOCUMENT_CAT> EMS_PARTICIPANT_DOCUMENT_CAT { get; set; }
        public DbSet<EMS_PARTICIPANT_DOCUMENT_LINK> EMS_PARTICIPANT_DOCUMENT_LINKS { get; set; }
        public DbSet<EMS_PARTICIPANT_DOCUMENT_FILE> EMS_PARTICIPANT_DOCUMENT_FILES { get; set; }
        public DbSet<EMS_PARTICIPANT_DOCUMENT_CNTR> EMS_PARTICIPANT_DOCUMENT_CNTR { get; set; }
        public DbSet<EMS_EQUITYHOLDER_YTD_COMP> EMS_EQUITYHOLDER_YTD_COMP { get; set; }
        public DbSet<EMS_OPTIONEE_USER_CODES> EMS_OPTIONEE_USER_CODES { get; set; }
        public DbSet<EMS_EQH_TAX_DISTRIBUTION> EMS_EQH_TAX_DISTRIBUTIONS { get; set; }
        #endregion

        // espp
        #region ESPP
        public DbSet<ESPP_PLAN> ESPP_PLANS { get; set; }
        public DbSet<ESPP_VOLATILITY_RATE> ESPP_VOLATILITY_RATES { get; set; }
        public DbSet<ESPP_PLAN_FMV_DEFINITION> ESPP_PLAN_FMV_DEFINITIONS { get; set; }
        public DbSet<ESPP_OFFERING_PERIOD> ESPP_OFFERING_PERIODS { get; set; }
        public DbSet<ESPP_PAYROLL_ELECTION> ESPP_PAYROLL_ELECTIONS { get; set; }
        public DbSet<ESPP_PAYROLL_ELECTION_HISTORY> ESPP_PAYROLL_ELECTION_HISTORY { get; set; }
        public DbSet<ESPP_PURCHASE> ESPP_PURCHASES { get; set; }
        public DbSet<ESPP_PURCHASE_PERIOD> ESPP_PURCHASE_PERIODS { get; set; }
        public DbSet<ESPP_PLAN_RESERVE_SHARES> ESPP_PLAN_RESERVE_SHARES { get; set; }
        public DbSet<ESPP_RNDG_AND_PRCSN> ESPP_RNDG_AND_PRCSN { get; set; }
        public DbSet<ESPP_RNDG_AND_PRCSN_PURPOSE> ESPP_RNDG_AND_PRCSN_PURPOSES { get; set; }
        public DbSet<ESPP_YR_CONTRIBS> ESPP_YR_CONTRIBS { get; set; }
        public DbSet<ESPP_ENROLLMENT_PERIOD> ESPP_ENROLLMENT_PERIODS { get; set; }
        public DbSet<ESPP_EMPLOYEE_TRANSACTION> ESPP_EMPLOYEE_TRANSACTIONS { get; set; }
        public DbSet<ESPP_SALE_DISP_PURCH_LOT> ESPP_SALE_DISP_PURCH_LOTS { get; set; }
        public DbSet<ESPP_EMPLOYEE_ENROLLMENT> ESPP_EMPLOYEE_ENROLLMENTS { get; set; }
        public DbSet<ESPP_DISPOSITIONS> ESPP_DISPOSITIONS { get; set; }
        public DbSet<ESPP_FORFEITURE_EXP_PERCENTAGE> ESPP_FORFEITURE_EXP_PERCENTAGES { get; set; }
        public DbSet<ESPP_ELIGIBILITY> ESPP_ELIGIBILITIES { get; set; }
        public DbSet<ESPP_EMPLOYEE_ACCOUNT> ESPP_EMPLOYEE_ACCOUNTS { get; set; }
        public DbSet<ESPP_ACTIVATEOP_WT> ESPP_ACTIVATEOP_WT { get; set; }
        public DbSet<ESPP_EMPLOYEE_DATA> ESPP_EMPLOYEE_DATA { get; set; }
        public DbSet<ESPP_ENROLLMENT_PERIOD_CNTR> ESPP_ENROLLMENT_PERIOD_CNTR { get; set; }
        public DbSet<ESPP_EQUITYHOLDER_PAYROLL_DATA> ESPP_EQUITYHOLDER_PAYROLL_DATA { get; set; }
        public DbSet<ESPP_NOTIFICATION_PREFERENCE> ESPP_NOTIFICATION_PREFERENCE { get; set; }
        public DbSet<ESPP_ACTIVATION> ESPP_ACTIVATION { get; set; }
        #endregion

        // lookups
        #region Lookups
        public DbSet<BS__LOOKUP_CATEGORY> BS__LOOKUP_CATEGORIES { get; set; }
        public DbSet<BS__LOOKUP_VALUE> BS__LOOKUP_VALUES { get; set; }
        public DbSet<BS__LOOKUP_VALUE_CATALOG> BS__LOOKUP_VALUE_CATALOGS { get; set; }
        public DbSet<EMS_LOOKUP_CATEGORY_TYPE> EMS_LOOKUP_CATEGORY_TYPES { get; set; }
        public DbSet<BS__EMS_STATUS_CODE_LOOKUP> BS__EMS_STATUS_CODE_LOOKUPS { get; set; }
        public DbSet<EMS_APP_VERSION> EMS_APP_VERSIONS { get; set; }
        public DbSet<EMS_CURRENCY_EXCHANGE_RATE> EMS_CURRENCY_EXCHANGE_RATES { get; set; }
        #endregion

        // workflow
        #region Workflow
        public DbSet<EMS_WORKFLOW_STEP> EMS_WORKFLOW_STEPS { get; set; }
        public DbSet<EMS_WORKFLOW_TYPE> EMS_WORKFLOW_TYPES { get; set; }
        public DbSet<EMS_WORKFLOW_QUEUE> EMS_WORKFLOW_QUEUES { get; set; }
        public DbSet<EMS_WORKFLOW_ITEM> EMS_WORKFLOW_ITEMS { get; set; }
        public DbSet<EMS_WORKFLOW_ITEM_CODE> EMS_WORKFLOW_ITEM_CODES { get; set; }
        public DbSet<EMS_WORKFLOW_ITEM_CODE_TYPE> EMS_WORKFLOW_ITEM_CODE_TYPES { get; set; }
        public DbSet<EMS_WORKFLOW_NOTIFICATION> EMS_WORKFLOW_NOTIFICATIONS { get; set; }
        public DbSet<EMS_WORKFLOW_NOTIFICATION_LIST> EMS_WORKFLOW_NOTIFICATION_LISTS { get; set; }
        public DbSet<EMS_WORKFLOW_EMAIL> EMS_WORKFLOW_EMAILS { get; set; }
        public DbSet<EMS_JOB_PARMS> EMS_JOB_PARMS { get; set; }
        public DbSet<EMS_JOB_QUEUE> EMS_JOB_QUEUES { get; set; }
        public DbSet<EMS_JOB_QUEUE_LOG> EMS_JOB_QUEUE_LOGS { get; set; }
        public DbSet<EMS_JOB_PRIORITIES> EMS_JOB_PRIORITIES { get; set; }
        public DbSet<EMS_JOB_TYPES> EMS_JOB_TYPES { get; set; }
        public DbSet<EMS_JOB_STATUS_CODES> EMS_JOB_STATUS_CODES { get; set; }
        public DbSet<EMS_APP_SERVICE_PRIORITY_OVR> EMS_APP_SERVICE_PRIORITY_OVR { get; set; }
        public DbSet<EMS_APP_SERVICE_REGISTRY> EMS_APP_SERVICE_REGISTRY { get; set; }
        public DbSet<EMS_APP_SERVICE_VALIDATION> EMS_APP_SERVICE_VALIDATION { get; set; }
        public DbSet<EMS_WORKFLOW_CONFIGURATION> EMS_WORKFLOW_CONFIGURATIONS { get; set; }
        public DbSet<EMS_WORKFLOW_ALERT> EMS_WORKFLOW_ALERTS { get; set; }
        public DbSet<EMS_JOB_SCH_ERROR_LOG> EMS_JOB_SCH_ERROR_LOGS { get; set; }
        public DbSet<EMS_JOB_SCH_EVENT> EMS_JOB_SCH_EVENTS { get; set; }
        public DbSet<EMS_JOB_SCH_FREQUENCY_TYPE> EMS_JOB_SCH_FREQUENCY_TYPES { get; set; }
        public DbSet<EMS_JOB_SCH_PERIOD_TYPE> EMS_JOB_SCH_PERIOD_TYPES { get; set; }
        public DbSet<EMS_COMPANY_NOTIFICATION> EMS_COMPANY_NOTIFICATIONS { get; set; }
        public DbSet<EMS_WEB_SITE_OBJECT> EMS_WEB_SITE_OBJECTS { get; set; }
        public DbSet<EMS_WEB_SITE_OBJECT_CTL> EMS_WEB_SITE_OBJECT_CTLS { get; set; }
        #endregion

        // reports
        #region Reports
        public DbSet<EMS_REPORT_BATCH_SCHEDULE> EMS_REPORT_BATCH_SCHEDULES { get; set; }
        public DbSet<EMS_REPORT_BATCH_PARM> EMS_REPORT_BATCH_PARMS { get; set; }
        public DbSet<EMS_REPORT_BATCH> EMS_REPORT_BATCH { get; set; }
        public DbSet<EMS_REPORT_BATCH_ENTRY> EMS_REPORT_BATCH_ENTRY { get; set; }
        public DbSet<EMS_REPORT_BATCH_AWARD_TYPE> EMS_REPORT_BATCH_AWARD_TYPES { get; set; }
        public DbSet<EMS_REPORT_BATCH_REPORT_PARAM> EMS_REPORT_BATCH_REPORT_PARAMS { get; set; }
        public DbSet<EMS_REPORT> EMS_REPORTS { get; set; }
        public DbSet<EMS_REPORT_DISPLAY_PARM_GROUP> EMS_REPORT_DISPLAY_PARM_GROUPS { get; set; }
        public DbSet<EMS_REPORT_PARAMETER> EMS_REPORT_PARAMETERS { get; set; }
        public DbSet<EMS_REPORT_COMPANY> EMS_REPORT_COMPANY { get; set; }
        public DbSet<EMS_REPORT_SQL> EMS_REPORT_SQL { get; set; }
        public DbSet<EMS_REPORT_COLUMN> EMS_REPORT_COLUMNS { get; set; }
        public DbSet<EMS_REPORT_GROUP_VISIBILITY> EMS_REPORT_GROUP_VISIBILITY { get; set; }
        public DbSet<EMS_REPORT_COLUMN_GROUP> EMS_REPORT_COLUMN_GROUPS { get; set; }
        public DbSet<EMS_REPORT_DISPLAY_PARM_GROUP1> EMS_REPORT_DISPLAY_PARM_GROUP1 { get; set; }
        public DbSet<EMS_REPORT_ROLE_VISIBILITY> EMS_REPORT_ROLE_VISIBILITY { get; set; }
        public DbSet<EMS_REPORT_PARAMETER_GROUP> EMS_REPORT_PARAMETER_GROUP { get; set; }
        public DbSet<EMS_REPORT_PARAMETER_GROUP1> EMS_REPORT_PARAMETER_GROUP1 { get; set; }
        public DbSet<EMS_REPORT_PARAMETER_GROUP2> EMS_REPORT_PARAMETER_GROUP2 { get; set; }
        public DbSet<EMS_REPORT_PARAMETER_TEMPLATE> EMS_REPORT_PARAMETER_TEMPLATES { get; set; }
        public DbSet<EMS_REPORT_SELECTION_SETTINGS> EMS_REPORT_SELECTION_SETTINGS { get; set; }
        public DbSet<EMS_REPORT_CATEGORY> EMS_REPORT_CATEGORIES { get; set; }
        public DbSet<EMS_REPORT_SUBCATEGORY> EMS_REPORT_SUBCATEGORIES { get; set; }
        public DbSet<EMS_USER_PREFERENCE> EMS_USER_PREFERENCES { get; set; }
        public DbSet<EMS_USER_PREFERENCE_TYPE> EMS_USER_PREFERENCE_TYPES { get; set; }
        public DbSet<EMS_REPORT_AUDIENCE> EMS_REPORT_AUDIENCES { get; set; }
        public DbSet<EMS_REPORT_FREQUENCY> EMS_REPORT_FREQUENCIES { get; set; }
        public DbSet<EMS_EVENT_PERFORMANCE_MONITOR> EMS_EVENT_PERFORMANCE_MONITORS { get; set; }
        public DbSet<EMS_REPORT_FILTERS> EMS_REPORT_FILTERS { get; set; }
        public DbSet<EMS_REPORT_ERROR_LOG> EMS_REPORT_ERROR_LOGS { get; set; }
        public DbSet<EMS_EMPLOYEE_FORM> EMS_EMPLOYEE_FORMS { get; set; }
        public DbSet<EMS_EMPLOYEE_FORM_TO_ROLE> EMS_EMPLOYEE_FORM_TO_ROLES { get; set; }
        #endregion

        // Report Restriction
        #region Report Restriction
        public virtual DbSet<EMS_REPORT_RESTRICTION_CATEGORY_VALUE> EMS_REPORT_RESTRICTION_CATEGORY_VALUE { get; set; }
        public virtual DbSet<EMS_REPORT_RESTRICTION_ENTITY> EMS_REPORT_RESTRICTION_ENTITY { get; set; }
        public virtual DbSet<EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE> EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE { get; set; }
        public virtual DbSet<EMS_REPORT_RESTRICTION_REPORT_VALUE> EMS_REPORT_RESTRICTION_REPORT_VALUE { get; set; }
        public virtual DbSet<EMS_REPORT_RESTRICTION_USER_MAPPING> EMS_REPORT_RESTRICTION_USER_MAPPING { get; set; }

        #endregion

        // importer
        #region Importer
        public DbSet<IMP_IMPORTERPARAMETERTABLE> IMP_IMPORTERPARAMETERTABLE { get; set; }
        public DbSet<IMP_RUNLOG> IMP_RUNLOG { get; set; }
        public DbSet<IMP_ERRORLOG> IMP_ERRORLOG { get; set; }
        public DbSet<EMS_IMP_ERROR_CODES> EMS_IMP_ERROR_CODES { get; set; }
        public DbSet<EMS_IMPORT_SECURITY> EMS_IMPORT_SECURITY { get; set; }
        public DbSet<IMP_ERRORLOG_CACHE> IMP_ERRORLOG_CACHE { get; set; }
        #endregion

        // taxes
        #region Taxes
        public DbSet<EMS_TAX_ITEM> EMS_TAX_ITEMS { get; set; }
        public DbSet<EMS_TRANSACTION_TAX_LIST> EMS_TRANSACTION_TAX_LISTS { get; set; }
        public DbSet<EMS_TAX_ITEM_DETAIL> EMS_TAX_ITEM_DETAILS { get; set; }
        public DbSet<EMS_TAX_ITEM_TRANSACTIONS> EMS_TAX_ITEM_TRANSACTIONS { get; set; }
        public DbSet<EMS_TAX_ITEM_WITHHOLDING> EMS_TAX_ITEM_WITHHOLDINGS { get; set; }
        public DbSet<EMS_RS_TAXABLE_EVENT> EMS_RS_TAXABLE_EVENTS { get; set; }
        #endregion
        // section 16
        #region Section 16
        public DbSet<EMS_SECTION16_EVENT_LOG> EMS_SECTION16_EVENT_LOG { get; set; }
        #endregion

        // integrations
        #region Integrations
        public DbSet<EMS_INTG> EMS_INTG { get; set; }
        public DbSet<EMS_INTG_PROVIDER> EMS_INTG_PROVIDERS { get; set; }
        public DbSet<EMS_INTG_TYPE> EMS_INTG_TYPES { get; set; }
        public DbSet<EMS_INTG_LOG_STATUS> EMS_INTG_LOG_STATUS { get; set; }
        public DbSet<EMS_INTG_EVENT_LOG> EMS_INTG_EVENT_LOGS { get; set; }
        public DbSet<EMS_INTG_VALIDATION_ERRORS> EMS_INTG_VALIDATION_ERRORS { get; set; }
        public DbSet<EMS_INTG_TARGET_TYPE> EMS_INTG_TARGET_TYPES { get; set; }
        public DbSet<EMS_INTG_DATASET> EMS_INTG_DATASETS { get; set; }
        public DbSet<EMS_INTG_DATASET_TYPE> EMS_INTG_DATASET_TYPES { get; set; }
        public DbSet<EMS_INTG_DATASET_FILE> EMS_INTG_DATASET_FILES { get; set; }
        public DbSet<EMS_INTG_FILE_TYPE> EMS_INTG_FILE_TYPES { get; set; }
        #endregion

        // views
        #region Views
        public DbSet<V_EMS_P_DOC_LINK> V_EMS_P_DOC_LINK { get; set; }
        public DbSet<V_EMS_ALL_AWARDS> V_EMS_ALL_AWARDS { get; set; }
        public DbSet<V_EMS_ALL_AWARDS_CALCS> V_EMS_ALL_AWARDS_CALCS { get; set; }
        public DbSet<V_EMS_ALL_STATUS_AWARDS> V_EMS_ALL_STATUS_AWARDS { get; set; }
        #endregion

        //Fx Currency Rates
        #region FxRates 
        public DbSet<EMS_CURRENCY> EMS_CURRENCIES { get; set; }
        public DbSet<EMS_FXRATE> EMS_FXRATES { get; set; }
        public DbSet<EMS_FXRATE_OVERRIDE> EMS_FXRATE_OVERRIDES { get; set; }

        #region FxRates Views

        public DbSet<V_EMS_FX_RATE> VEmsFxRates { get; set; }

        #endregion  FxRates Views

        #endregion FxRates

        //home
        #region Home
        public DbSet<EMS_HOMEPAGE_MESSAGE> EMS_HOMEPAGE_MESSAGES { get; set; }
        #endregion

        //features
        #region Features
        public DbSet<EMS_FEATURE> EMS_FEATURES { get; set; }
        public DbSet<EMS_FEATURE_COMPANY> EMS_FEATURE_COMPANIES { get; set; }
        public DbSet<EMS_FEATURE_PARTNER> EMS_FEATURE_PARTNERS { get; set; }
        public DbSet<EMS_FEATURE_PARTNER_ISSUER> EMS_FEATURE_PARTNER_ISSUERS { get; set; }
        public DbSet<FEATURE_FILTER> FEATURE_FILTERS { get; set; }
        #endregion

        //metrics
        #region Metrics
        public DbSet<METRICS_BDBI_CACHELOADS> METRICS_BDBI_CACHELOADS { get; set; }
        public DbSet<METRICS_BDBI_DAILYDETAIL> METRICS_BDBI_DAILYDETAIL { get; set; }
        public DbSet<METRICS_BDBI_DAILYSUMMARY> METRICS_BDBI_DAILYSUMMARY { get; set; }
        public DbSet<METRICS_BDBI_FILETRANSFERS> METRICS_BDBI_FILETRANSFERS { get; set; }
        #endregion

        //notifications
        #region Notifications
        public DbSet<NOTIFICATION_AUTOMATION> NOTIFICATION_AUTOMATIONS { get; set; }
        public DbSet<NOTIFICATION_CONFIG> NOTIFICATION_CONFIGS { get; set; }
        public DbSet<NOTIFICATION_CONFIG_NAME> NOTIFICATION_CONFIG_NAMES { get; set; }
        public DbSet<NOTIFICATION_GROUP> NOTIFICATION_GROUPS { get; set; }
        public DbSet<NOTIFICATION_QUEUE> NOTIFICATION_QUEUE { get; set; }
        public DbSet<NOTIFICATION_QUEUE_STATE> NOTIFICATION_QUEUE_STATES { get; set; }
        public DbSet<NOTIFICATION_SCHEDULE> NOTIFICATION_SCHEDULES { get; set; }
        public DbSet<NOTIFICATION_TEMPLATE> NOTIFICATION_TEMPLATES { get; set; }
        public DbSet<NOTIFICATION_TOKEN> NOTIFICATION_TOKENS { get; set; }
        public DbSet<NOTIFICATION_TRACKING_STATE> NOTIFICATION_TRACKING_STATES { get; set; }
        public DbSet<NOTIFICATION_TYPE> NOTIFICATION_TYPES { get; set; }
        public DbSet<NOTIFICATION_TYPE_GROUP> NOTIFICATION_TYPE_GROUPS { get; set; }
        public DbSet<NOTIFICATION_TYPE_TEMPLATE> NOTIFICATION_TYPE_TEMPLATES { get; set; }
        public DbSet<NOTIFICATION_EMAILSANDBOX> NOTIFICATION_EMAILSANDBOX { get; set; }
        #endregion

        //partner integrations
        #region Partner integrations
        public DbSet<PARTINT_DICTIONARY_KEY> PARTINT_DICTIONARY_KEYS { get; set; }
        public DbSet<PARTINT_DICTIONARY_VALUE> PARTINT_DICTIONARY_VALUES { get; set; }
        public DbSet<PARTINT_ISSUER> PARTINT_ISSUERS { get; set; }
        public DbSet<PARTINT_NOTIFICATION> PARTINT_NOTIFICATIONS { get; set; }
        public DbSet<PARTINT_NOTIFICATION_SCHEDULE> PARTINT_NOTIFICATION_SCHEDULES { get; set; }
        public DbSet<PARTINT_PARTNER> PARTINT_PARTNERS { get; set; }
        #endregion

        //long shares
        #region Long Shares
        public DbSet<EMS_LONG_SHARES_LOT> EMS_LONG_SHARES_LOTS { get; set; }
        public DbSet<EMS_LONG_SHARES_TRANSACTION> EMS_LONG_SHARES_TRANSACTIONS { get; set; }
        public DbSet<EMS_LONG_SHARES_EVENT_ERROR> EMS_LONG_SHARES_EVENT_ERRORS { get; set; }
        public DbSet<EMS_LONG_SHARES_EVENT_LOG> EMS_LONG_SHARES_EVENT_LOG { get; set; }
        public DbSet<EMS_LONG_SHARES_RS_SALE_INT_BATCH> EMS_LONG_SHARES_RS_SALE_INT_BATCHES { get; set; }
        #endregion

        //schema properties
        #region Schema properties
        public DbSet<EMS_SCHEMA_PROPERTY_MAST_NAME> EMS_SCHEMA_PROPERTY_MAST_NAME { get; set; }
        public DbSet<EMS_SCHEMA_PROPERTY_MAST_VALUE> EMS_SCHEMA_PROPERTY_MAST_VALUE { get; set; }
        #endregion

        //seed capital
        #region Seed capital
        public DbSet<EmsSeedCapital> SeedCapital { get; set; }
        public DbSet<EMS_PROPOSED_SEEDCAPITAL> EMS_PROPOSED_SEEDCAPITALS { get; set; }
        public DbSet<EMS_SEEDCAPITAL_CONVERSIONS> SeedCapitalConversions { get; set; }
        public DbSet<EmsVariableInterestRate> VariableInterestRates { get; set; }
        public DbSet<EMS_INTEREST_RATE_SCHEDULE> InterestRateSchedules { get; set; }
        public DbSet<EMS_SEEDCAPITAL_SECURITY_ISSUE> EMS_SEEDCAPITAL_SEC_ISSUE { get; set; }
        public DbSet<EMS_SEEDCAPITAL_PAYMENT> SeedCapitalPayments { get; set; }
        #endregion

        //token store
        #region Token store
        public DbSet<TOKEN_STORE> TOKEN_STORE { get; set; }
        public DbSet<TOKEN_VALIDITY> TOKEN_VALIDITY { get; set; }
        #endregion

        //audit
        #region Audit
        public DbSet<AH_AUDIT_TYPE> AH_AUDIT_TYPE { get; set; }
        public DbSet<AH_AUDIT_TYPE_NODE> AH_AUDIT_TYPE_NODE { get; set; }
        public DbSet<AH_AUDIT_JOIN_INFO> AH_AUDIT_JOIN_INFO { get; set; }
        #endregion

        //document management
        #region Document management
        public DbSet<DOCUMENT_ENVELOPE> DOCUMENT_ENVELOPES { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_DOCUMENT> DOCUMENT_ENVELOPE_DOCUMENTS { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_EVENT> DOCUMENT_ENVELOPE_EVENTS { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_RECIPIENT> DOCUMENT_ENVELOPE_RECIPIENTS { get; set; }
        public DbSet<DOCUMENT_PACKAGE> DOCUMENT_PACKAGES { get; set; }
        public DbSet<DOCUMENT_PACKAGE_DOCUMENT> DOCUMENT_PACKAGE_DOCUMENTS { get; set; }
        public DbSet<DOCUMENT_PKG_RCPT_LINK> DOCUMENT_PKG_RCPT_LINKS { get; set; }
        public DbSet<DOCUMENT_PACKAGE_RECIPIENT> DOCUMENT_PACKAGE_RECIPIENTS { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_RELEASE_QUEUE> DOCUMENT_ENVELOPE_RELEASE_QUEUE { get; set; }

        #endregion

        // Company Contact 2
        #region Company Contact 2
        public DbSet<COMPANY_CONTACT> COMPANY_CONTACT { get; set; }
        public DbSet<COMPANY_CONTACT_DISTGROUP> COMPANY_CONTACT_DISTGROUP { get; set; }
        public DbSet<DOCUMENT_PACKAGE_RELEASE> DOCUMENT_PACKAGE_RELEASES { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_RCPT_LINK> DOCUMENT_ENVELOPE_RCPT_LINKS { get; set; }
        public DbSet<DOCUMENT_ENVELOPE_MESSAGE> DOCUMENT_ENVELOPE_MESSAGES { get; set; }
        #endregion

        // Preclearance
        #region Preclearance
        public DbSet<PRECLEARANCE_REQUEST> PRECLEARANCE_REQUESTS { get; set; }
        public DbSet<EMS_ATTESTATION_MESSAGE> EMS_ATTESTATION_MESSAGES { get; set; }
        #endregion

        // Outcome Scenario
        #region Outcome Scenarrio
        public DbSet<EMS_OUTCOME_SCENARIO> EMS_OUTCOME_SCENARIOS { get; set; }
        public DbSet<EMS_SCENARIO_ADJUSTMENT> EMS_SCENARIO_ADJUSTMENTS { get; set; }
        public DbSet<EMS_OUTCOME_SCENARIO_LINK> EMS_OUTCOME_SCENARIO_LINKS { get; set; }
        #endregion

        #region Carve-out
        public DbSet<EMS_CARVE_OUT> EMS_CARVE_OUTS { get; set; }
        public DbSet<EMS_CARVE_OUT_VALUE_DETAIL> EMS_CARVE_OUT_VALUE_DETAILS { get; set; }
        public DbSet<EMS_CARVE_OUT_ALLOCATION> EMS_CARVE_OUT_ALLOCATIONS { get; set; }
        #endregion

        // Migration
        public DbSet<MIG_MIGRATION_SCHEDULE> MIG_MIGRATION_SCHEDULES { get; set; }
        public DbSet<MIG_MIGRATED_DATA> MIG_MIGRATED_DATAS { get; set; }

        public DbSet<EMS_REPORT_JSON_DATA> EMS_REPORT_JSON_DATA { get; set; }

        #region Imports
        public DbSet<IMP_ATTACHMENTS_STAGING> IMP_ATTACHMENTS_STAGINGS { get; set; }
        public DbSet<IMP_UPLOAD_DOCUMENTS_STAGING> IMP_UPLOAD_DOCUMENTS_STAGINGS { get; set; }
        public DbSet<IMP_LSSALES_STAGING> IMP_LSSALES_STAGINGS { get; set; }
        public DbSet<IMP_PPT_CONTACTS_STAGING> IMP_PPT_CONTACTS_STAGINGS { get; set; }
        #endregion

        #region Investor View

        public DbSet<INV_FIRM_COMPANY_LINK> INV_FIRM_COMPANY_LINKS { get; set; }
        #endregion

        #region Logi
        public DbSet<LOGI_EMS_REPORT> LOGI_EMS_REPORT { get; set; }
        public DbSet<LOGI_EMS_REPORT_COMPANY_MAP> LOGI_EMS_REPORT_COMPANY_MAP { get; set; }
        public DbSet<LOGI_EMS_REPORT_CAT_SUBCAT_MAP> LOGI_EMS_REPORT_CAT_SUBCAT_MAP { get; set; }
        public DbSet<LOGI_EMS_REPORT_COMPANY> LOGI_EMS_REPORT_COMPANY { get; set; }
        public DbSet<LOGI_REPORT_EMS_USER_PREFERENCE> LOGI_REPORT_EMS_USER_PREFERENCE { get; set; }
        public DbSet<LOGI_EMS_REPORT_CATEGORY> LOGI_EMS_REPORT_CATEGORY { get; set; }
        public DbSet<LOGI_EMS_REPORT_SUBCATEGORY> LOGI_EMS_REPORT_SUBCATEGORY { get; set; }

        #endregion

        #region Plan Pour Over
        public DbSet<EMS_PLAN_POUR_OVER_ACTIVITY_TYPE> EMS_PLAN_POUR_OVER_ACTIVITY_TYPE { get; set; }
        public DbSet<EMS_PLAN_POUR_OVER> EMS_PLAN_POUR_OVER { get; set; }
        #endregion

        #region Continous Import
        public DbSet<CONTIMP_FILE> CONTIMP_FILES { get; set; }
        public DbSet<CONTIMP_FILE_STATUS> CONTIMP_FILE_STATUSES { get; set; }
        #endregion

        #region Custom Imports
        public DbSet<EMS_CIMP_FILE_TYPE> EMS_CIMP_FILE_TYPES { get; set; }
        public DbSet<EMS_CIMP_FILE_TYPE_CATEGORY> EMS_CIMP_FILE_TYPE_CATEGORIES { get; set; }
        public DbSet<EMS_CIMP_FILE_TYPE_CONFIG> EMS_CIMP_FILE_TYPE_CONFIGS { get; set; }
        public DbSet<EMS_CIMP_COLUMN> EMS_CIMP_COLUMNS { get; set; }
        public DbSet<EMS_CIMP_COLUMN_FEATURE_RELATION> EMS_CIMP_COLUMN_FEATURE_RELATIONS { get; set; }
        public DbSet<EMS_CIMP_LAYOUT> EMS_CIMP_LAYOUTS { get; set; }
        public DbSet<EMS_CIMP_LAYOUT_COLUMN> EMS_CIMP_LAYOUT_COLUMNS { get; set; }
        public DbSet<EMS_CIMP_STAGING> EMS_CIMP_STAGINGS { get; set; }
        public DbSet<EMS_CIMP_STAGING_ROW_DETAIL> EMS_CIMP_STAGING_ROW_DETAILS { get; set; }
        #endregion
        public DbSet<EMS_TERM_RULE> EMS_TERM_RULE { get; set; }
        public DbSet<EMS_TERM_RULE_QLF_CRIT> EMS_TERM_RULE_QLF_CRIT { get; set; }
        public DbSet<APPLICATION_LOG> APPLICATION_LOG { get; set; }
        public DbSet<EMS_GRANT_MOBILITY_TAXATION> EMS_GRANT_MOBILITY_TAXATION { get; set; }
        public DbSet<EMS_RS_TERM_RVS> EMS_RS_TERM_RVS { get; set; }
        public DbSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS { get; set; }
        public DbSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT { get; set; }
        public DbSet<BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS> BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS { get; set; }

        #region Company Plan Rules
        public DbSet<BS__EMS_COMPANY_RULE> BS__EMS_COMPANY_RULE { get; set; }
        public DbSet<BS__EMS_PLAN_COMPANY_RULE> BS__EMS_PLAN_COMPANY_RULE { get; set; }
        public DbSet<BS__EMS_RULE_GRANT_TYPE_MAPPING> BS__EMS_RULE_GRANT_TYPE_MAPPING { get; set; }

        public DbSet<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING> BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING { get; set; }

        #endregion


        public DbSet<LOCKDOWN_MASTER> LOCKDOWN_MASTERS { get; set; }
        public DbSet<PEC_MASTER> PEC_MASTERS { get; set; }
        public DbSet<EMS_CUSTOM_EXPENSING_DATES> EMS_CUSTOM_EXPENSING_DATES { get; set; }
        public DbSet<EMS_TRANSFER_MANUAL_HOLD> EMS_TRANSFER_MANUAL_HOLDS { get; set; }
        public DbSet<EMS_RS_TERM_RVS> EMS_RS_TERM_RVS { get; set; }

        /// <summary>
        /// All entity wiring happens here. Convention will be to create a separate configuration file that contains the entity
        /// mappings in the appropriate project subfolder, then add that configuration here. This will keep the size down.
        /// </summary>
        /// <param name="modelBuilder">Base builder that is generated from the base class constructor.</param>
        [Trace]
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(DefaultSchema);

            modelBuilder.Configurations.Add(new EMS_TERM_RULE_QLF_COND_ARG_Configuration());

            modelBuilder.Configurations.Add(new EmsEquityHolderAttributeConfiguration());
            modelBuilder.Configurations.Add(new EmsEquityHolderAttributeMappingConfiguration());
            modelBuilder.Configurations.Add(new EmsEquityHolderAttributeHistoryConfiguration());
            modelBuilder.Configurations.Add(new EmsEquityHolderAttributeFutureDataConfiguration());
            modelBuilder.Configurations.Add(new EMS_RE_BATCH_RPT_Configuration());

            modelBuilder.Configurations.Add(new EmsGrantAttributeConfiguration());
            modelBuilder.Configurations.Add(new EmsGrantAttributeOptionMappingConfiguration());
            modelBuilder.Configurations.Add(new EmsGrantAttributeRSAwardMappingConfiguration());
            modelBuilder.Configurations.Add(new EmsGrantAttributeDataTypeConfiguration());
            modelBuilder.Configurations.Add(new EmsGrantAttributeListValueConfiguration());

            modelBuilder.Configurations.Add(new EmsTransactionAttributeConfiguration());
            modelBuilder.Configurations.Add(new EmsTransactionAttributeDataTypeConfiguration());
            modelBuilder.Configurations.Add(new EmsTransactionAttributeOptionExerciseConfiguration());
            modelBuilder.Configurations.Add(new EmsTransactionAttributeRsEventConfiguration());
            //modelBuilder.Configurations.Add(new EmsTransactionAttributeStockRepurchaseConfiguration());

            // Wrapper functions
            #region Wrapper functions
            modelBuilder.Conventions.Add(new F_REGEXP_INSTR_Convention());
            modelBuilder.Conventions.Add(new F_CONCAT_Convention());
            modelBuilder.Conventions.Add(new F_TO_CHAR_Convention());
            modelBuilder.Conventions.Add(new F_DATE_TO_CHAR_Convention());
            #endregion

            // load function conventions
            #region load function conventions
            modelBuilder.Conventions.Add(new F_WRAP_PAYROLL_SITE_ID_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_GRANT_SHARE_BALANCE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_SHARES_CANCELLED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_RS_SHARE_BALANCE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_RS_SHARE_OUTSTANDING_Convention());
            modelBuilder.Conventions.Add(new F_EMS_RS_SHARES_VESTED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_PIU_SHARES_REPURCHASED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_RS_GET_SHARES_FORF_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EMS_SERV_U_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_DEU_CANCELLED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_TRANSACTION_TAXABLE_GAIN_Convention());
            modelBuilder.Conventions.Add(new F_EMS_TRANSACTION_TAX_AMOUNT_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_TRX_TYPE_RS_Convention());
            modelBuilder.Conventions.Add(new F_EMS_PERF_INCREMENTAL_SHARES_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_RS_SHARES_CANCELLED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_SHARES_VESTED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_SHARES_VESTED_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQUITYHOLDER_NAME_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_GRANT_NUMBER_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_AWARD_NUMBER_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_AWARD_PREFIX_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_AWARD_SUFFIX_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_GRANT_PREFIX_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_FMT_GRANT_SUFFIX_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EMS_RPT_SAVE_PARMS_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EQH_TERM_DATE_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_GRANT_VESTED_BALANCE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_EXERCISABLE_SHARES_Convention());
            modelBuilder.Conventions.Add(new F_EMS_RS_DIV_EQ_TOTAL_VESTED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_DEU_TOTAL_AWARDED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_DEU_INC_BANKED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_DEU_SCHED_VEST_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EXER_EXERCISE_COST_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EXER_CASH_ISSUED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EXER_FEE_AMOUNT_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_MAX_SHARES_FOR_EXERCISE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EQH_STATUS_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EXER_SHARES_ISSUED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PPT_EXER_COST_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_TAX_TRANS_TYPE_CODE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_TERM_OPTION_TYPE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EXER_TAX_AMOUNT_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EXER_RESIDUAL_AMOUNT_Convention());
            modelBuilder.Conventions.Add(new F_EMS_TRANSACTION_TAXITEM_COST_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_LOOKUP_ID_Convention());
            modelBuilder.Conventions.Add(new F_EMS_ROUND_VALUE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_ROUND_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_SPLIT_FACTOR_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_DATE_STATUS_CHANGE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EQH_HIRE_DATE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EQH_TERM_TYPE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_LAST_VAL_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_LAST_VAL_LOOKUP_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_LAST_VAL_LOOKUP_NULL_Convention());
            modelBuilder.Conventions.Add(new F_EMS_BAT_LOG_DIFF_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_SCHEDULE_STATUS_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_SCHEDULE_FREQ_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_SCHEDULE_NEXTRUNTIME_Convention());
            modelBuilder.Conventions.Add(new F_EMS_DAYSOFWEEK_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_NEXT_AS_OF_DATE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_MARKET_PRICE2_Convention());
            modelBuilder.Conventions.Add(new F_EMS_DIVIDEND_RATE_Convention());
            modelBuilder.Conventions.Add(new F_EMS_DIVIDEND_PER_SHARE_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_GET_OUTSTND_SHARES_Convention());
            modelBuilder.Conventions.Add(new F_BS__EMS_GET_AUTHSHRS_Convention());
            modelBuilder.Conventions.Add(new F_EMS_EQH_MOST_RECENT_STAT_CHG_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_SHRS_AVAIL_FOR_SALE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EQH_QUALIFIEDSTATUS_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_VESTED_LESS_CANCELLED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_ESPP_ELECTIONDATE_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_ESPP_ELECTIONAMT_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_CERT_PREFIX_AND_NUM_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EXER_NET_PROCEEDS_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EMS_GET_SHARES_VESTED_Convention());
            modelBuilder.Conventions.Add(new F_PART_BROKERAGE_ACCT_COUNT_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_EMS_IS_EQH_IN_BLACKOUTPERIOD_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_GET_MARKET_PRICE_Convention());
            modelBuilder.Conventions.Add(new F_GET_CONNECTOR_COMPANY_PROP_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_NEXT_SCHEDULE_TIME_Convention());
            modelBuilder.Conventions.Add(new F_EMS_GET_LAST_REFRESH_TIMESTAMP_Convention());
            modelBuilder.Conventions.Add(new F_EMS_TO_NUMBER_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_PKG_EJQ_REPORTJOB_PATH_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_IS_DEU_PAYMENT_PROCESSED_Convention());
            modelBuilder.Conventions.Add(new F_WRAP_GET_FORFEITUREMETHOD_Convention());
            #endregion

            // Identity specific entities. Needed since we aren't using the standard ASP identity tables.
            #region Identity specific entities.
            modelBuilder.Configurations.Add(new IdentityUserLoginConfiguration());
            modelBuilder.Configurations.Add(new IdentityUserRoleConfiguration());
            modelBuilder.Configurations.Add(new IdentityRoleConfiguration());
            #endregion

            // Accounting
            #region Accounting
            modelBuilder.Configurations.Add(new EMS_FISCAL_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_VOLATILITY_RATE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_VOLATILITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_CE_PERFORMANCE_configuration());
            modelBuilder.Configurations.Add(new EMS_PERFORMANCE_FLAG_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTIONS_EXPECTED_LIFE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PEER_GROUP_VOL_CALC_Configuration());
            modelBuilder.Configurations.Add(new EMS_PEER_GRP_CALC_TICKERS_Configuration());
            modelBuilder.Configurations.Add(new EMS_PEER_GROUP_PROFILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PEER_GROUP_TICKER_PRICES_Configuration());
            modelBuilder.Configurations.Add(new EMS_PEER_GROUP_TICKERS_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_VESTING_SCHED_SEGMENT_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_VESTING_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_VESTING_TEMPLATE_Configurations());
            modelBuilder.Configurations.Add(new BS__EMS_VESTING_TMPLT_SEGMENT_Configurations());
            modelBuilder.Configurations.Add(new EMS_PERF_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PERF_SEGMENT_METRIC_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_PERFHYBRID_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RECHARGE_ENTITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_RECHARGE_EXER_MARKET_VAL_Configuration());
            modelBuilder.Configurations.Add(new EMS_RECHARGE_ALLOC_RULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RECHARGE_COUNTRY_RULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAXABLE_GAIN_RULE_Configuration());
            #endregion

            // users
            #region users
            modelBuilder.Configurations.Add(new BS__EMS_USER_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_ROLE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_USER_ROLE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_WEB_SITE_SESSION_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_USER_SECURITY_LEVEL_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_CONTACT_INFO_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_WEB_SITE_SESSION_VAR_Configuration());
            modelBuilder.Configurations.Add(new EMS_WEB_SITE_TIMEOUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_WEB_SITE_HELP_Configuration());
            modelBuilder.Configurations.Add(new EMS_OAUTH_REFRESH_TOKEN_Configuration());
            modelBuilder.Configurations.Add(new EMS_SSO_COMMUNITY_USER_Configuration());
            modelBuilder.Configurations.Add(new EMS_SSO_MAP_Configuration());
            modelBuilder.Configurations.Add(new EMS_DNS_RESERVED_NAME_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_WEB_SITE_SESSION_DATA_Configuration());
            modelBuilder.Configurations.Add(new EMS_WEB_SITE_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_USER_AT_LARGE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_USER_PASSWORDS_Configuration());
            modelBuilder.Configurations.Add(new EMS_CERTENT_INTERNAL_USER_Configuration());
            modelBuilder.Configurations.Add(new EMS_VIEW_ROUTE_SECURITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_EMPLOYEE_FORM_Configuration());
            modelBuilder.Configurations.Add(new EMS_EMPLOYEE_FORM_TO_ROLE_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_USER_MAPPING_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_ROLE_GROUP_MAPPING_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_DATASOURCE_MAPPING_Configuration());
            modelBuilder.Configurations.Add(new EMS_DATASOURCE_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_DATACUBE_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_DATACUBE_MAPPING_Configuration());
            modelBuilder.Configurations.Add(new EMS_GLOBAL_CACHE_Configuration());
            #endregion

            // menus
            #region menus
            modelBuilder.Configurations.Add(new BS__EMS_ROLE_MENU_ITEM_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_MENU_ITEM_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_MENU_ITEM_SECURITY_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITY_LEVEL_Configuration());
            modelBuilder.Configurations.Add(new EMS_APP_DEPLOYMENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_SCHEMA_PROPERTY_Configuration());
            modelBuilder.Configurations.Add(new EMS_API_ROUTE_SECURITY_Configuration());
            #endregion

            // management
            #region management
            modelBuilder.Configurations.Add(new EASIMGT_PRODUCT_ITEM_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_COMPANY_PRODUCT_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_BROKER_REP_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_COMPANY_SALESREP_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_SALESREP_PROD_COMRATE_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_INVOICE_HEADER_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_INVOICE_DETAIL_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_COMPANY_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EASIMGT_COMPANY_BILLING_EVENT_Configuration());
            #endregion

            // broker
            #region broker
            modelBuilder.Configurations.Add(new EMS_AUTOEXSVC_Configuration());
            modelBuilder.Configurations.Add(new EMS_AUTOEX_UPLOAD_ERROR_Configuration());
            modelBuilder.Configurations.Add(new EMS_AUTOEX_COMPANY_LIST_Configuration());
            modelBuilder.Configurations.Add(new EMS_AUTOEX_COMPANY_FILTER_Configuration());
            modelBuilder.Configurations.Add(new EMS_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_INTERFACE_LIST_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_BROKER_INTERFACE_Configuration());
            modelBuilder.Configurations.Add(new IMP_MASTERINPUT_Configuration());
            modelBuilder.Configurations.Add(new IMP_DELIMITER_VALIDATION_Configuration());
            modelBuilder.Configurations.Add(new IMP_DETAILINPUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_AUTOEX_COMPANY_CONFIG_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_BROKER_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_BROKER_TIER_Configuration());
            modelBuilder.Configurations.Add(new EMS_TIER_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMP_BROKER_REL_SETTING_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_PART_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_SPRTD_DIST_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_SPRTD_TRANS_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_TRANS_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_FIX_BROKER_SESSION_Configuration());
            modelBuilder.Configurations.Add(new EMS_STOCK_EXCHANGE_Configuration());
            modelBuilder.Configurations.Add(new EMS_STOCK_EXCHANGE_TICKERS_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_ONLINE_TEXT_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_FIX_TAG_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXCHANGE_HOLIDAY_Configuration());
            modelBuilder.Configurations.Add(new EMS_BANK_HOLIDAY_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_DIST_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_SUPPORT_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_BROKER_FEE_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_FEE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CMPBRK_LIMIT_ORD_CHG_SPRTD_Configuration());
            modelBuilder.Configurations.Add(new EMS_LIMIT_ORDER_CHANGE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_QUEUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_EDIT_QUEUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_QUEUE_STATE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_EVENT_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_EVENT_STATUS_Configuration());
            modelBuilder.Configurations.Add(new EMS_EVENT_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_VALIDATION_ERROR_Configuration());
            modelBuilder.Configurations.Add(new EMS_BROKER_VALIDATION_KEYNAME_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_VALIDATION_ERROR_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_COMPANY_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_COMPANY_APPROVE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_FILE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_FILE_DATATYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_CACHE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_FILE_DEPENDENCY_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_PROPERTY_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_INTERFACE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_RELATIONSHIP_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_KEYNAME_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_KEY_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_AWARD_PROP_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_GRANT_PROP_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_EQHOLDER_PROP_Configuration());
            modelBuilder.Configurations.Add(new EMS_CONNECTOR_COMPANY_PROP_Configuration());
            modelBuilder.Configurations.Add(new CDI_CACHE_CONTROL_Configuration());
            modelBuilder.Configurations.Add(new CDI_CACHE_TABLE_Configuration());
            #endregion

            // company
            #region company
            modelBuilder.Configurations.Add(new BS__EMS_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_COMPANY_ROLE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_COMPANY_ROLE_USER_Configuration());
            modelBuilder.Configurations.Add(new BS__COMPANY_LOOKUP_CATEGORY_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_EXTENDED_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_CONTACT_Configuration());
            modelBuilder.Configurations.Add(new EMS_ONLINE_TEXT_PURPOSE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_ENTITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_ENTITY_RATE_Configuration());
            modelBuilder.Configurations.Add(new EMS_ALLOWABLE_LOGIN_IP_ADDR_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_AUTH_USER_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_AUTH_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_PRICE_FEED_CONFIG_Configuration());
            modelBuilder.Configurations.Add(new EMS_SSO_PROVIDER_Configuration());
            modelBuilder.Configurations.Add(new EMS_SSO_PRIVATE_CERTIFICATE_Configuration());
            modelBuilder.Configurations.Add(new EMS_SORT_BUCKETS_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_FILE_DATA_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_CLONED_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_ENCRYPTIONKEYS_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_EXTRACTS_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_SOFT_DELETES_Configuration());
            modelBuilder.Configurations.Add(new EMS_DEL_SUPPLEMENTAL_OVERRIDES_Configuration());
            modelBuilder.Configurations.Add(new EMS_DOCUMENT_IMAGE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PRICE_FEED_ERROR_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_VENDOR_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new EMS_VENDOR_SERVICE_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_FILE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_SSO_TOKEN_TRACKING_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_WEB_SITE_SESSION_SSO_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_HOME_PAGE_MSG_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_FILE_FILTER_Configuration());
            #endregion
            // communication
            #region communication
            modelBuilder.Configurations.Add(new EMS_DOCUMENT_MERGE_SQL_Configuration());
            #endregion

            // awards
            #region awards
            modelBuilder.Configurations.Add(new BS__EMS_SAR_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_OPTION_GRANT_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_WARRANT_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_OPTION_GRANT_NEXT_NUM_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_TAX_PMNT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_RS_TAX_PMNT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_PAYMENT_METHOD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSACTION_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_Configuration());
            modelBuilder.Configurations.Add(new EMS_AWARD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_AWARD_LOAN_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_NQSO_STATE_LIMITATIONS_Configuration());
            modelBuilder.Configurations.Add(new EMS_AWARDTYPE_TRNXTYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_TX_PMNT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_TRANSFER_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_CANCELLATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_STOCK_REPURCHASE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_BANKING_Configuration());
            modelBuilder.Configurations.Add(new EMS_ISO_DD_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOAN_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOAN_WINDOW_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOAN_WINDOW_INTEREST_RATE_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOAN_PAYMENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_FVO_FROM_AWARDS_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_FIELD_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_ENTITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_GROUP_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_FIELD_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_MASK_ATTRIBUTE_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOGIDATACUBE_MASK_FOLDER_DATA_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_FILTERS_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_FILTER_FIELD_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_FILTER_USER_MAPPING_Configuration());
            modelBuilder.Configurations.Add(new EMS_GRANT_DOCUMENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_AWARD_GRANT_CODE_Configuration());
            modelBuilder.Configurations.Add(new EMS_AWARD_LABEL_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_FICA_TAX_AWARDS_Configurations());
            modelBuilder.Configurations.Add(new EMS_OPTION_FAIR_VALUE_DETAILS_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_CANCELLATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPT_EXP_OVR_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_GRANT_PARAMETER_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_TERM_ACTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_DTA_BALANCE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_RELEASED_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_PARAMETER_Configuration());
            modelBuilder.Configurations.Add(new EMS_RSU_DEFERRAL_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_EXP_OVR_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_FAIR_VALUE_DETAILS_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_TERM_ACTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_DTA_BALANCE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PERFORMANCE_AWARD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PERFORMANCE_TREATMENT_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_AWARD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_SERVICE_PERIOD_OVERRIDE_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTION_GRANT_BROKER_CODES_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_AWARD_BROKER_CODES_Configuration());
            modelBuilder.Configurations.Add(new EMS_GRANT_TRANSFER_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_VESTING_SEGMENTS_Configuration());
            modelBuilder.Configurations.Add(new EMS_CUSTOM_EXPENSING_DATES_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSFER_MANUAL_HOLD_Configuration());
            modelBuilder.Configurations.Add(new EMS_GRANT_MOBILITY_TAXATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPT_TERM_RVS_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_TERM_RVS_Configuration());
            #endregion

            // securities
            #region securities
            modelBuilder.Configurations.Add(new BS__EMS_SECURITIES_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROPOSED_SECURITIES_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITY_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROPOSED_SECURITY_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITIES_AUTH_SHARES_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROPOSED_SECURITY_AUTH_SHARES_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITY_ISSUE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITY_MARKET_PRICE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SECURITY_SPLIT_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_BLACKOUT_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_BLACKOUT_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_BLACKOUT_PERIOD_CATEGORIES_Configuration());
            modelBuilder.Configurations.Add(new EMS_BLACKOUT_PERIOD_ELECTION_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_DIVIDEND_Configuration());
            modelBuilder.Configurations.Add(new EMS_DIVIDEND_Configuration());
            modelBuilder.Configurations.Add(new EMS_DIVIDEND_TRANSACT_Configuration());
            #endregion

            // exercises
            #region exercises
            modelBuilder.Configurations.Add(new EMS_EXERCISE_ORDER_CANC_REASON_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_ACTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_ACTION_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_COST_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_COST_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_PARAMETER_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_SAR_EXERCISE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_STOCK_OPTION_EXERCISE_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOAN_EXERCISE_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSACTION_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_STOCK_OPT_EXER_NXT_NUM_Configuration());
            modelBuilder.Configurations.Add(new EMS_ORDER_Configuration());
            modelBuilder.Configurations.Add(new EMS_ORDER_NEXT_NUM_Configuration());
            modelBuilder.Configurations.Add(new EMS_ORDER_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_FIX_ORDER_Configuration());
            modelBuilder.Configurations.Add(new EMS_FIX_ORDER_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXERCISE_TRANSACTION_Configuration());
            #endregion

            // plans
            #region plans
            modelBuilder.Configurations.Add(new EMS_SHARE_DISTRIBUTION_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_SHARE_DISTRIBUTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_LTEIP_PLAN_Configuration());
            modelBuilder.Configurations.Add(new EMS_LTEIP_PERF_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_LTEIP_PLAN_PAYOUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_LTEIP_AWARD_PAYOUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_LTEIP_AWARD_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_Configuration());
            modelBuilder.Configurations.Add(new EMS_PSU_PLAN_PARAMETERS_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_STOCK_OPTION_PLAN_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROPOSED_PLAN_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_PLAN_RESERVE_SHARES_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_RESTRICTION_EXEMPTED_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_STK_OPT_PLAN_PROVISION_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_PAYMENT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_PLAN_PAYMENT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_PAYMENT_METHOD_Configuration());
            modelBuilder.Configurations.Add(new EMS_ROUNDING_Configuration());
            modelBuilder.Configurations.Add(new EMS_ROUNDING_PURPOSE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_TERM_ACTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_RESERVE_FACTOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANCHE_ACCELERATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_FMV_DEFINITION_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_FMV_DEFINITION_Configuration());
            modelBuilder.Configurations.Add(new EMS_PLAN_DIV_EQUIV_Configuration());
            modelBuilder.Configurations.Add(new EMS_PERF_SCHEDULE_2_PLAN_Configuration());
            modelBuilder.Configurations.Add(new EMS_DIV_EQUIV_PAYMENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_DIV_EQUIVALENTS_Configuration());
            modelBuilder.Configurations.Add(new EMS_DEU_CANCELLATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_FORFEITURE_EXP_PERCENTAGE_Configuration());
            modelBuilder.Configurations.Add(new EMS_EXPECTED_VEST_FACTOR_Configuration());
            // Proposed
            modelBuilder.Configurations.Add(new EMS_PROP_OPTION_GRANT_NEXT_NUM_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_PLAN_RESERVE_SHARES_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_PLAN_RESERVE_FACTOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_PLAN_PROVISION_Configuration());
            modelBuilder.Configurations.Add(new EMS_PROP_PLAN_TERM_ACTION_Configuration());
            #endregion

            // equityholders
            #region equityholders
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_ADVISOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_DATA_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_CONTACT_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_LOCATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_LOOKUP_CATEG_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_ADVISOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_TAX_ENTITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQH_COST_SHARING_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_DOCUMENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_DOCUMENT_CAT_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_DOCUMENT_LINK_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_DOCUMENT_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_PARTICIPANT_DOCUMENT_CNTR_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_YTD_COMP_Configuration());
            modelBuilder.Configurations.Add(new EMS_OPTIONEE_USER_CODES_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQH_TAX_DISTRIBUTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_EQUITYHOLDER_GROUP_MEMBER_Configuration());
            #endregion

            // espp
            #region espp
            modelBuilder.Configurations.Add(new ESPP_PLAN_Configuration());
            modelBuilder.Configurations.Add(new ESPP_VOLATILITY_RATE_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PLAN_FMV_DEFINITION_Configuration());
            modelBuilder.Configurations.Add(new ESPP_OFFERING_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PAYROLL_ELECTION_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PAYROLL_ELECTION_HISTORY_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PURCHASE_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PURCHASE_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new ESPP_PLAN_RESERVE_SHARES_Configuration());
            modelBuilder.Configurations.Add(new ESPP_RNDG_AND_PRCSN_Configuration());
            modelBuilder.Configurations.Add(new ESPP_RNDG_AND_PRCSN_PURPOSE_Configuration());
            modelBuilder.Configurations.Add(new ESPP_YR_CONTRIBS_Configuration());
            modelBuilder.Configurations.Add(new ESPP_ENROLLMENT_PERIOD_Configuration());
            modelBuilder.Configurations.Add(new ESPP_EMPLOYEE_TRANSACTION_Configuration());
            modelBuilder.Configurations.Add(new ESPP_SALE_DISP_PURCH_LOT_Configuration());
            modelBuilder.Configurations.Add(new ESPP_EMPLOYEE_ENROLLMENT_Configuration());
            modelBuilder.Configurations.Add(new ESPP_DISPOSITIONS_Configuration());
            modelBuilder.Configurations.Add(new ESPP_FORFEITURE_EXP_PERCENTAGE_Configuration());
            modelBuilder.Configurations.Add(new ESPP_ELIGIBILITY_Configuration());
            modelBuilder.Configurations.Add(new ESPP_ACTIVATEOP_WT_Configuration());
            modelBuilder.Configurations.Add(new ESPP_EMPLOYEE_ACCOUNT_Configuration());
            modelBuilder.Configurations.Add(new ESPP_EMPLOYEE_DATA_Configuration());
            modelBuilder.Configurations.Add(new ESPP_ENROLLMENT_PERIOD_CNTR_Configuration());
            modelBuilder.Configurations.Add(new ESPP_EQUITYHOLDER_PAYROLL_DATA_Configuration());
            modelBuilder.Configurations.Add(new ESPP_NOTIFICATION_PREFERENCE_Configuration());
            modelBuilder.Configurations.Add(new ESPP_ACTIVATION_Configuration());
            #endregion

            // lookups
            #region lookups
            modelBuilder.Configurations.Add(new BS__LOOKUP_CATEGORY_Configuration());
            modelBuilder.Configurations.Add(new BS__LOOKUP_VALUE_Configuration());
            modelBuilder.Configurations.Add(new BS__LOOKUP_VALUE_CATALOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_LOOKUP_CATEGORY_TYPE_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_STATUS_CODE_LOOKUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_APP_VERSION_Configuration());
            modelBuilder.Configurations.Add(new EMS_CURRENCY_EXCHANGE_RATE_Configuration());
            #endregion

            // workflow
            #region workflow
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_STEP_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_QUEUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_ITEM_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_ITEM_CODE_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_ITEM_CODE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_NOTIFICATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_NOTIFICATION_LIST_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_EMAIL_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_PARMS_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_QUEUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_QUEUE_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_PRIORITIES_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_TYPES_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_STATUS_CODES_Configuration());
            modelBuilder.Configurations.Add(new EMS_APP_SERVICE_PRIORITY_OVR_Configuration());
            modelBuilder.Configurations.Add(new EMS_APP_SERVICE_REGISTRY_Configuration());
            modelBuilder.Configurations.Add(new EMS_APP_SERVICE_VALIDATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_CONFIGURATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_WORKFLOW_ALERT_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_SCH_ERROR_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_SCH_EVENT_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_SCH_FREQUENCY_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_JOB_SCH_PERIOD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_WEB_SITE_OBJECT_Configuration());
            modelBuilder.Configurations.Add(new EMS_WEB_SITE_OBJECT_CTL_Configuration());
            modelBuilder.Configurations.Add(new EMS_COMPANY_NOTIFICATION_Configuration());
            #endregion

            // reports
            #region reports
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_PARM_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_ENTRY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_AWARD_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_BATCH_REPORT_PARAM_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_DISPLAY_PARM_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_PARAMETER_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_SQL_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_COLUMN_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_GROUP_VISIBILITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_COLUMN_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_DISPLAY_PARM_GROUP1_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_ROLE_VISIBILITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_PARAMETER_GROUP_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_PARAMETER_GROUP1_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_PARAMETER_GROUP2_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_PARAMETER_TEMPLATE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_SELECTION_SETTINGS_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_CATEGORY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_SUBCATEGORY_Configuration());
            modelBuilder.Configurations.Add(new EMS_USER_PREFERENCE_Configuration());
            modelBuilder.Configurations.Add(new EMS_USER_PREFERENCE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_AUDIENCE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_FREQUENCY_Configuration());
            modelBuilder.Configurations.Add(new EMS_EVENT_PERFORMANCE_MONITOR_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_FILTERS_Configuration());
            #endregion

            // Report Restriction
            #region Report Restriction
            modelBuilder.Configurations.Add(new EMS_REPORT_RESTRICTION_ENTITY_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_RESTRICTION_CATEGORY_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_REPORT_RESTRICTION_USER_MAPPING_Configuration());

            #endregion

            // importer
            #region importer
            modelBuilder.Configurations.Add(new IMP_IMPORTERPARAMETERTABLE_Configuration());
            modelBuilder.Configurations.Add(new IMP_RUNLOG_Configuration());
            modelBuilder.Configurations.Add(new IMP_RUNLOGSTATE_Configuration());
            modelBuilder.Configurations.Add(new IMP_ERRORLOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_IMP_ERROR_CODES_Configuration());
            modelBuilder.Configurations.Add(new EMS_IMPORT_SECURITY_Configuration());
            modelBuilder.Configurations.Add(new IMP_ERRORLOG_CACHE_Configuration());
            #endregion

            // taxes
            #region taxes
            modelBuilder.Configurations.Add(new EMS_TAX_ITEM_Configuration());
            modelBuilder.Configurations.Add(new EMS_TRANSACTION_TAX_LIST_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_ITEM_DETAIL_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_ITEM_TRANSACTIONS_Configuration());
            modelBuilder.Configurations.Add(new EMS_TAX_ITEM_WITHHOLDING_Configuration());
            modelBuilder.Configurations.Add(new EMS_RS_TAXABLE_EVENT_Configuration());
            #endregion

            // section 16
            #region section 16
            modelBuilder.Configurations.Add(new EMS_SECTION16_EVENT_LOG_Configuration());
            #endregion

            // integrations
            #region integrations
            modelBuilder.Configurations.Add(new EMS_INTG_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_PROVIDER_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_LOG_STATUS_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_EVENT_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_VALIDATION_ERRORS_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_TARGET_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_DATASET_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_DATASET_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_DATASET_FILE_Configuration());
            modelBuilder.Configurations.Add(new EMS_INTG_FILE_TYPE_Configuration());
            #endregion

            // views
            #region views
            modelBuilder.Configurations.Add(new V_EMS_P_DOC_LINK_Configuration());
            modelBuilder.Configurations.Add(new V_EMS_ALL_AWARDS_Configuration());
            modelBuilder.Configurations.Add(new V_EMS_ALL_STATUS_AWARDS_Configuration());
            modelBuilder.Configurations.Add(new V_EMS_ALL_AWARDS_CALC_Configuration());
            #endregion

            //home
            #region home
            modelBuilder.Configurations.Add(new EMS_HOMEPAGE_MESSAGE_Configuration());
            #endregion

            //Fx Rates
            #region Fx Rates

            modelBuilder.Configurations.Add(new EMS_FXRATE_OVERRIDE_Configuration());
            modelBuilder.Configurations.Add(new EMS_FXRATE_Configuration());
            modelBuilder.Configurations.Add(new V_EMS_FX_RATE_Configuration());

            #endregion

            //features
            #region features
            modelBuilder.Configurations.Add(new EMS_FEATURE_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new EMS_FEATURE_Configuration());
            modelBuilder.Configurations.Add(new EMS_FEATURE_PARTNER_Configuration());
            modelBuilder.Configurations.Add(new EMS_FEATURE_PARTNER_ISSUER_Configuration());
            modelBuilder.Configurations.Add(new FEATUREFILTER_Configuration());
            #endregion

            //metrics
            #region metrics
            modelBuilder.Configurations.Add(new METRICS_BDBI_DAILYDETAILS_Configuration());
            modelBuilder.Configurations.Add(new METRICS_BDBI_DAILYSUMMARY_Configuration());
            modelBuilder.Configurations.Add(new METRICS_BDBI_CACHELOADS_Configuration());
            modelBuilder.Configurations.Add(new METRICS_BDBI_FILETRANSFERS_Configuration());
            #endregion

            //notifications
            #region notifications
            modelBuilder.Configurations.Add(new NOTIFICATION_AUTOMATION_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_CONFIG_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_CONFIG_NAME_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_GROUP_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_QUEUE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_QUEUE_STATE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TEMPLATE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TRACKING_STATE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TYPE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TYPE_GROUP_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TYPE_TEMPLATE_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_TOKEN_Configuration());
            modelBuilder.Configurations.Add(new NOTIFICATION_QUEUE_EVENT_Configuration());
            #endregion

            //partner integrations
            #region partner integrations
            modelBuilder.Configurations.Add(new PARTINT_DICTIONARY_KEY_Configuration());
            modelBuilder.Configurations.Add(new PARTINT_DICTIONARY_VALUE_Configuration());
            modelBuilder.Configurations.Add(new PARTINT_ISSUER_Configuration());
            modelBuilder.Configurations.Add(new PARTINT_NOTIFICATION_Configuration());
            modelBuilder.Configurations.Add(new PARTINT_NOTIFICATION_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new PARTINT_PARTNER_Configuration());
            #endregion

            //long shares
            #region long shares
            modelBuilder.Configurations.Add(new EMS_LONG_SHARES_LOT_Configuration());
            modelBuilder.Configurations.Add(new EMS_LONG_SHARES_TRANSACTION_Configuration());
            modelBuilder.Configurations.Add(new EMS_LONG_SHARES_EVENT_LOG_Configuration());
            modelBuilder.Configurations.Add(new EMS_LONG_SHARES_RS_SALE_INT_BATCH_Configuration());
            #endregion

            //schema properties
            #region schema properties
            modelBuilder.Configurations.Add(new EMS_SCHEMA_PROPERTY_MAST_NAME_Configuration());
            modelBuilder.Configurations.Add(new EMS_SCHEMA_PROPERTY_MAST_VALUE_Configuration());
            #endregion

            //seed capital
            #region seed capital
            modelBuilder.Configurations.Add(new EmsSeedCapitalConfiguration());
            modelBuilder.Configurations.Add(new EMS_PROPOSED_SEEDCAPITAL_Configuration());
            modelBuilder.Configurations.Add(new EMS_SEEDCAPITAL_CONVERSIONS_Configuration());
            modelBuilder.Configurations.Add(new EmsVariableInterestRateConfiguration());
            modelBuilder.Configurations.Add(new EMS_INTEREST_RATE_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new EMS_SEEDCAPITAL_SECURITY_ISSUE_Configuration());
            modelBuilder.Configurations.Add(new EMS_SEEDCAPITAL_PAYMENT_Configuration());
            #endregion

            //token store
            #region token store
            modelBuilder.Configurations.Add(new TOKEN_STORE_Configuration());
            modelBuilder.Configurations.Add(new TOKEN_VALIDITY_Configuration());
            #endregion

            //audit
            #region audit
            modelBuilder.Configurations.Add(new AH_AUDIT_TYPE_Configuration());
            modelBuilder.Configurations.Add(new AH_AUDIT_TYPE_NODE_Configuration());
            modelBuilder.Configurations.Add(new AH_AUDIT_JOIN_INFO_Configuration());
            #endregion

            //document management
            #region document management
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_DOCUMENT_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_EVENT_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_MESSAGE_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_RCPT_LINK_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_ENVELOPE_RECIPIENT_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_PACKAGE_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_PACKAGE_DOCUMENT_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_PACKAGE_RECIPIENT_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_PACKAGE_RELEASE_Configuration());
            modelBuilder.Configurations.Add(new DOCUMENT_PKG_RCPT_LINK_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageDistribution_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageExerciseAgreement_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageGrantAcceptance_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageStandAlone_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientCompanyContact_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientDynamic_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientEquityHolder_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkBeneficiary_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkCompanyContact_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkDistributionGroup_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkEquityHolder_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkExercise_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkGrantPackageCode_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkOption_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkPIURepurchase_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkPlan_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkRsAward_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkRsEvent_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkSecurity_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkSecurityIssue_Configuration());
            modelBuilder.Configurations.Add(new DocumentPackageRecipientLinkSeedCapitalIssue_Configuration());
            #endregion

            // Company Contact 2
            #region Company Contact 2
            modelBuilder.Configurations.Add(new COMPANY_CONTACT_Configuration());
            modelBuilder.Configurations.Add(new COMPANY_CONTACT_DISTGROUP_Configuration());
            #endregion

            // Preclearance
            #region Preclearance
            modelBuilder.Configurations.Add(new PRECLEARANCE_REQUEST_Configuration());
            modelBuilder.Configurations.Add(new EMS_ATTESTATION_MESSAGE_Configuration());
            #endregion

            // Analytics
            #region Outcome Scenario
            modelBuilder.Configurations.Add(new OUTCOME_SCENARIO_Configuration());
            modelBuilder.Configurations.Add(new SCENARIO_ADJUSTMENT_Configuration());
            #endregion

            #region Carve-out
            modelBuilder.Configurations.Add(new EMS_CARVE_OUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_CARVE_OUT_VALUE_DETAIL_Configuration());
            modelBuilder.Configurations.Add(new EMS_CARVE_OUT_ALLOCATION_Configuration());
            #endregion

            modelBuilder.Configurations.Add(new BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_PROCESS_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_REPORT_Configuration());
            modelBuilder.Configurations.Add(new BS__EMS_RETIREMENT_ELIGIBILITY_BATCH_FAILURE_RECORDS_Configuration());

            // Migration
            modelBuilder.Configurations.Add(new MIG_MIGRATION_SCHEDULE_Configuration());
            modelBuilder.Configurations.Add(new MIG_MIGRATED_DATA_Configuration());

            #region Investor View

            modelBuilder.Configurations.Add(new INV_FIRM_COMPANY_LINK_Configuration());

            #endregion

            #region Imports
            modelBuilder.Configurations.Add(new IMP_ATTACHMENTS_STAGING_Configuration());
            modelBuilder.Configurations.Add(new IMP_UPLOAD_DOCUMENTS_STAGING_Configuration());
            modelBuilder.Configurations.Add(new IMP_LSSALES_STAGING_Configuration());
            modelBuilder.Configurations.Add(new IMP_PPT_CONTACTS_STAGING_Configuration());
            #endregion

            #region Continous Imports
            modelBuilder.Configurations.Add(new CONTIMP_FILE_Configuration());
            modelBuilder.Configurations.Add(new CONTIMP_FILE_STATUS_Configuration());
            #endregion

            #region Custom Imports
            modelBuilder.Configurations.Add(new EMS_CIMP_FILE_TYPE_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_FILE_TYPE_CONFIG_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_COLUMN_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_COLUMN_FEATURE_RELATION_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_LAYOUT_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_LAYOUT_COLUMN_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_STAGING_Configuration());
            modelBuilder.Configurations.Add(new EMS_CIMP_STAGING_ROW_DETAIL_Configuration());

            #endregion

            // Logi
            #region Logi
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_COMPANY_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_COMPANY_MAP_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_CATEGORY_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_CAT_SUBCAT_MAP_Configuration());
            modelBuilder.Configurations.Add(new LOGI_EMS_REPORT_SUBCATEGORY_Configuration());
            modelBuilder.Configurations.Add(new LOGI_REPORT_EMS_USER_PREFERENCE_Configuration());
            #endregion

            modelBuilder.Conventions.Add(new FunctionConvention(typeof(OracleFunctions)));

            modelBuilder.Configurations.Add(new LOCKDOWN_MASTER_Configuration());
            modelBuilder.Configurations.Add(new PEC_MASTER_Configuration());

            #region Plan Pour Over
            modelBuilder.Configurations.Add(new EmsPlanPourOverActivityTypeConfiguration());
            modelBuilder.Configurations.Add(new EmsPlanPourOverConfiguration());
            #endregion
        }

        [Trace]
        public ISequence GetSequence(string sequenceName)
        {
            return new Sequence(this, sequenceName);
        }

        [Trace]
        public IDbTransaction BeginTransaction()
        {
            return new OracleTransaction(this, IsolationLevel.Unspecified);
        }

        [Trace]
        public IDbTransaction BeginTransaction(IsolationLevel isolationLevel)
        {
            return new OracleTransaction(this, isolationLevel);
        }
    }
}