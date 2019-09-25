using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Home;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.BusinessLogic.Workflow;
using EM.Entities.Helpers;
using EM.Entities.SchemaProperties;
using EM.Entities.Users;
using EM.Entities.Workflow;
using EM.Tests.Core.WebApi;
using EM.Utilities.Extensions;
using log4net;
using Oracle.ManagedDataAccess.Client;
using Retry;

namespace EM.Tests.Core.Db
{
    public static class DbHelper
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(DbHelper));

        public static void EnsureActiveSmtpServer(this DbSetup db)
        {
            using (var trans = db.Database.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                if (!db.Database.EMS_WORKFLOW_CONFIGURATIONS.Any(e => e.STATUSCODE == "A"))
                {
                    var configurationId = db.Database.EMS_WORKFLOW_CONFIGURATIONS.Any() ?
                        db.Database.EMS_WORKFLOW_CONFIGURATIONS.Max(e => e.CONFIGURATIONID) + 1 : 1;

                    var config = new EMS_WORKFLOW_CONFIGURATION
                    {
                        CONFIGURATIONID = configurationId,
                        SMTP_SERVER = "smtp@example.com",
                        //SMTP_SERVER = "smtp.easiadmin.com",
                        STATUSCODE = "A",
                        //LASTMODDATETIME = db.GetSysdate(),
                        //PASSWORD = EnvironmentManager.Instance.MultipleRolesRW.Password,
                    };
                    log.Debug("Adding EMS_WORKFLOW_CONFIGURATION");
                    db.Database.EMS_WORKFLOW_CONFIGURATIONS.Add(config);
                    db.Database.SaveChanges();
                }
                trans.Commit();
            }
        }

        public static void UpdateWorkflowQueue(this DbSetup db)
        {
            db.Database.Database.ExecuteSqlCommand("BEGIN PKG_EMS_WORKFLOW.SP_PROCESS_WORKFLOW_DAILY; END;");
            db.Database.Database.ExecuteSqlCommand("BEGIN PKG_EMS_WORKFLOW.SP_PROCESS_WORKFLOW_INTRADAY; END;");
        }

        public static IList<WorkflowEmail> GetWorkflowEmails(this DbSetup db, int companyId, string emailTo, string emailSubject)
        {
            var filters = new Dictionary<string, List<string>>
            {
                { "emailTo", new List<string>{ emailTo } },
                { "emailSubject", new List<string>{ emailSubject } }
            };

            var emails = db.WorkflowRepository.GetWorkflowEmailHistory(companyId, 1000, 1, filters);
            return emails.Item2.Where(e => e.EmailTo == emailTo && e.EmailSubject == emailSubject).ToList();
        }

        public static void WaitForWorkflowEmail(this DbSetup db, int companyId, string emailTo, string emailSubject, TimeSpan timeSpan)
        {
            RetryHelper.Instance
                .Try(() => GetWorkflowEmails(db, companyId, emailTo, emailSubject))
                .WithTimeLimit(timeSpan)
                .Until(e => e.Any());
        }

        public static void SetWebSiteTimeout(this DbSetup db, int companyId, decimal timeoutInMinutes)
        {
            var sql = @"merge into EMS_WEB_SITE_TIMEOUT
                using DUAL on (COMPANYID = :CompanyId)
                when matched then update set TIMEOUTMINUTES = :timeoutInMinutes, LASTMODUSERID = 0, LASTMODDATETIME = SYSDATE
                when not matched then insert (COMPANYID, TIMEOUTMINUTES, LASTMODUSERID, LASTMODDATETIME) 
                values (:CompanyId, :timeoutInMinutes, 0, SYSDATE)";

            log.Debug($"Setting WebSiteTimeout to {timeoutInMinutes} minutes");
            db.Database.Database.ExecuteSqlCommand(sql, companyId, timeoutInMinutes);
            db.Database.SaveChanges();
        }

        public static void DeleteCustomInteractiveReport(this DbSetup db, string reportCode)
        {
            const decimal categoryId = 13; // 13 - user defined report
            var items = db.Database.EMS_REPORTS.Where(x => x.REPORTCODE == reportCode && x.CATEGORYID == categoryId);
            log.Debug($"Deleting {items.Count()} items from EMS_REPORTS table where REPORTCODE = {reportCode} and CATEGORYID = {categoryId}");
            db.Database.EMS_REPORTS.RemoveRange(items);
            db.Database.SaveChanges();
        }

        public static void DeleteReportCriteria(this DbSetup Db, int companyId, string criteriaName, string reportCode)
        {
            var items = Db.Database.EMS_REPORT_SELECTION_SETTINGS
                .Where(x => x.COMPANYID == companyId && x.SELECTIONSETTINGSNAME == criteriaName && x.REPORTCODE == reportCode);
            log.Debug($"Deleting {items.Count()} items from EMS_REPORT_SELECTION_SETTINGS table where SELECTIONSETTINGSNAME = {criteriaName} and REPORTCODE = {reportCode} and COMPANYID = {companyId}");
            Db.Database.EMS_REPORT_SELECTION_SETTINGS.RemoveRange(items);
            Db.Database.SaveChanges();
        }

        public static List<EMS_DOTNET_LOG> GetDotNetLogs(this DbSetup db, TimeSpan interval)
        {
            var p1 = new OracleParameter("INT", interval.TotalSeconds);

            var sql = @"select * from EMS_DOTNET_LOG 
                where LOGLEVEL <> 'INFO' and LOGENTRY > SYSDATE - numtodsinterval(:INT, 'second')
                order by LOGENTRY desc";

            return db.Database.Database.SqlQuery<EMS_DOTNET_LOG>(sql, p1).ToList();
        }

        public static List<PARTINT_API_LOG> GetParticipantIntegrationApiLogs(this DbSetup db, TimeSpan interval)
        {
            var p1 = new OracleParameter("INT", interval.TotalSeconds);

            var sql = @"select * from PARTINT_API_LOG 
                where LOGLEVEL <> 'INFO' and DATETIME > SYSDATE - numtodsinterval(:INT + 30, 'second')
                order by DATETIME desc";

            return db.Database.Database.SqlQuery<PARTINT_API_LOG>(sql, p1).ToList();
        }

        public static decimal GetUserId(this DbSetup Db, string Username)
        {
            return Db.Database.BS__EMS_USERS.Single(x => x.LOGINID == Username.ToUpper()).USERID;
        }

        public static string GetPassword(this DbSetup Db, string loginId)
        {
            return Db.UserRepository.GetPassword(loginId.ToUpper());
        }

        public static BS__EMS_USER ActivateUser(this DbSetup Db, string loginId)
        {
            var user = Db.Database.BS__EMS_USERS.Single(x => string.Equals(x.LOGINID.ToUpper(), loginId.ToUpper()));

            user.PASSWORDMUSTCHANGE = "N";
            user.PASSWORDMODIFIEDDATE = DateTime.Now;
            user.UNSUCCESSFULLOGINATTEMPTS = 0;
            user.ACCOUNTDISABLED = "N";
            user.PASSWORDNEVEREXPIRES = "Y";
            user.PASSWORDVALIDFORDAYS = 3650;
            Db.Database.SaveChanges();
            return user;
        }

        public static void AddCompanyRoleUser(this DbSetup Db, int CompanyId, int role, decimal userId, LegacySecurityLevel securityLevel = LegacySecurityLevel.ReadWrite, bool useNewUx = true)
        {
            log.Debug($"Adding {role} role for user {userId} for company {CompanyId}");

            if (!Db.Database.BS__EMS_USER_ROLES.Any(x => x.USERID == userId && x.ROLEID == role))
            {
                Db.Database.BS__EMS_USER_ROLES.Add(new BS__EMS_USER_ROLE()
                {
                    USERID = userId,
                    ROLEID = role,
                    LASTMODDATETIME = DateTime.Now,
                });
            }
            Db.Database.SaveChanges();

            if (!Db.Database.BS__EMS_COMPANY_ROLES.Any(cr => cr.COMPANYID == CompanyId && cr.ROLEID == role))
            {
                Db.Database.BS__EMS_COMPANY_ROLES.Add(new Entities.Companies.BS__EMS_COMPANY_ROLE
                {
                    COMPANYID = CompanyId,
                    ROLEID = role,
                    USENEWUX = useNewUx ? "Y" : "N",
                });
            }

            if (!Db.Database.BS__EMS_COMPANY_ROLE_USERS.Any(cru => cru.COMPANYID == CompanyId && cru.ROLEID == role && cru.USERID == userId))
            {
                Db.Database.BS__EMS_COMPANY_ROLE_USERS.Add(new Entities.Companies.BS__EMS_COMPANY_ROLE_USER
                {
                    USERID = userId,
                    ROLEID = role,
                    COMPANYID = CompanyId,
                    SECURITYLEVEL = (int)securityLevel,
                });
            }
            Db.Database.SaveChanges();
        }

        public static int CreateUser(this DbSetup db, string loginId, string password)
        {
            int userId = Enumerable.Single<int>(db.UserManagementRepository.CreateUser(new User
            {
                FirstName = loginId[0] + StaticRandom.GetString(),
                LastName = loginId.Substring(1),
            }, 0).CheckSuccess().CreatedIds);

            var userEntity = db.Database.BS__EMS_USERS.Single(x => x.USERID == userId);
            var parameters = new object[] {
                new OracleParameter("password", password),
                new OracleParameter("userid", userId)
            };
            db.Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT(:password) WHERE UPPER(USERID) = :userid", parameters);
            userEntity.LOGINID = loginId;
            userEntity.PASSWORDMUSTCHANGE = "N";
            userEntity.PASSWORDMODIFIEDDATE = DateTime.Now;
            userEntity.UNSUCCESSFULLOGINATTEMPTS = 0;
            userEntity.SSOENABLED = "N";
            userEntity.ACCOUNTDISABLED = "N";
            db.Database.SaveChanges();

            return userId;
        }

        public static void AddUserFederationMap(this DbSetup Db, int providerId, string federationId, string loginId)
        {
            var entity = new EMS_SSO_FEDERATIONID_MAP();
            entity.SSOMAPID = Enumerable.First<long>(Db.Database.Database.SqlQuery<long>("select SEQ_EMS_SSO_FEDID_MAP.NEXTVAL from dual")).ToInt();
            entity.FEDERATIONID = federationId;
            entity.PROVIDERID = providerId;
            entity.IDTYPE = new UserManagementTranslator().TranslateSsoFederationMapFieldType(SSOFederationMapFieldType.LoginID);
            entity.TABLENAME = "BS__EMS_USER";
            entity.FIELDNAME = "LOGINID";
            entity.FIELDVALUE = loginId;
            entity.LASTMODDATETIME = DateTime.Now;
            Db.Database.EMS_SSO_FEDERATIONID_MAP.Add(entity);
            Db.Database.SaveChanges();
        }

        public static void AddSsoCompanyRelation(this DbSetup Db, int providerId, int companyId)
        {
            var sql = @"merge into EMS_SSO_COMPANY_RELATION
                using DUAL on (providercompanyid = :providercompanyid and companyid = :companyid)
                when not matched then insert (providercompanyid, companyid) 
                values (:providercompanyid, :companyid)";

            Db.Database.Database.ExecuteSqlCommand(sql, providerId, companyId);
            Db.Database.SaveChanges();
        }

        public static void AddBrokerConnector(this DbSetup Db, decimal companyId, decimal brokerCompanyId, string connectorInterfaceCode)
        {
            var connector = Db.Database.EMS_CONNECTORS.Single(x =>
                x.COMPANYID == brokerCompanyId &&
                x.EMS_CONNECTOR_INTERFACE_TYPE.CONNECTORINTERFACETYPECODE == connectorInterfaceCode &&
                x.EMS_CONNECTOR_TYPE.CONNECTORTYPECODE == "Broker");

            if (!Db.Database.EMS_CONNECTOR_COMPANY.Any(x => x.CONNECTORID == connector.CONNECTORID && x.COMPANYID == companyId))
            {
                using (var dbContextTransaction = Db.Database.Database.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    var id = Db.Database.EMS_CONNECTOR_COMPANY.Max(x => x.CONNECTORCOMPANYID) + 1;

                    Db.Database.EMS_CONNECTOR_COMPANY.Add(new Entities.Connectors.EMS_CONNECTOR_COMPANY()
                    {
                        CONNECTORCOMPANYID = id,
                        CONNECTORID = connector.CONNECTORID,
                        COMPANYID = companyId,
                        ENABLED = "Y",
                        IMPORTSCHEDULEID = null,
                        EXPORTSCHEDULEID = null,
                        RELEASELOOKBACKDAYS = 0,
                        LASTMODUSERID = 0,
                        AUTOAPPROVEFLAG = "N",
                        ONETIMEAPPROVEFLAG = "N",
                        INIMPLEMENTATION = "N",
                    });
                    Db.Database.SaveChanges();

                    var parameters = new object[] {
                        new OracleParameter("in_connectorid", connector.CONNECTORID),
                        new OracleParameter("in_companyid", companyId)
                    };
                    Db.Database.Database.ExecuteSqlCommand("BEGIN pkg_ems_connector_interface.configure_connector_company(in_connectorid => :in_connectorid, in_companyid => :in_companyid); END;", parameters);

                    dbContextTransaction.Commit();
                }
            }
        }

        public static void AddBrokerConnector(this DbSetup Db, decimal companyId, string brokerCompanyName, string connectorInterfaceCode)
        {
            var brokerCompanyId = Db.Database.BS__EMS_COMPANIES.Single(x => x.COMPANYNAME == brokerCompanyName).COMPANYID;
            AddBrokerConnector(Db, companyId, (decimal)brokerCompanyId, connectorInterfaceCode);
        }

        public static int CreateDashboardMessage(this DbSetup Db, DashboardMessage dashboardMessage)
        {
            int homePageMessageId = 0;
            using (var t = Db.Database.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                homePageMessageId = Enumerable.Single<int>(Db.Database.Database.SqlQuery<int>("select SEQ_EMS_homepagemsg.nextval from dual"));
                Db.Database.EMS_HOMEPAGE_MESSAGES.Add(new Entities.Home.EMS_HOMEPAGE_MESSAGE
                {
                    FIRSTDISPLAYDATE = dashboardMessage.FirstDisplayDate,
                    LASTDISPLAYDATE = dashboardMessage.LastDisplayDate,
                    WIDGET = WidgetEnumTranslator.Translate(dashboardMessage.Widget),
                    MESSAGETITLE = dashboardMessage.MessageTitle,
                    MESSAGE = dashboardMessage.Message,
                    ROLEID = dashboardMessage.RoleId,
                    HOMEPAGEMSGID = homePageMessageId
                });
                Db.Database.SaveChanges();
                t.Commit();
            }
            return homePageMessageId;
        }

        public static void DeleteDashboardMessage(this DbSetup Db, int homePageMessageId)
        {
            Db.Database.EMS_HOMEPAGE_MESSAGES.Remove(Db.Database.EMS_HOMEPAGE_MESSAGES.Single(e => e.HOMEPAGEMSGID == homePageMessageId));
            Db.Database.SaveChanges();
        }

        public static IList<string> GetActiveServices(this DbSetup Db, string machineName)
        {
            return Enumerable.ToList<string>(Db.Database.EMS_APP_SERVICE_REGISTRY
                    .Where(s => s.MACHINENAME.ToUpper() == machineName.ToUpper())
                    .Select(s => s.SERVICENAME));
        }

        public static string GetSchemaProperty(this DbSetup Db, string schemaName, string name)
        {
            var nameEntity = Db.Database.EMS_SCHEMA_PROPERTY_MAST_NAME.Single(x => x.NAME == name);
            var valueEntity = Db.Database.EMS_SCHEMA_PROPERTY_MAST_VALUE.SingleOrDefault(x => x.SCHEMAPROPERTYNAMEID == nameEntity.SCHEMAPROPERTYNAMEID && x.SCHEMANAME.ToUpper() == schemaName.ToUpper());
            if (valueEntity == null)
            {
                return nameEntity.DEFAULTVALUE;
            }
            else
            {
                return valueEntity.VALUE;
            }
        }

        public static void SetSchemaProperty(this DbSetup Db, string schemaName, string name, string value)
        {
            var sysdate = new Lazy<DateTime>(() => Db.SysDate());

            decimal nameId;
            lock (Db)
            {
                var nameEntity = Db.Database.EMS_SCHEMA_PROPERTY_MAST_NAME.SingleOrDefault(x => x.NAME == name);
                if (nameEntity == null)
                {
                    Db.Database.EMS_SCHEMA_PROPERTY_MAST_NAME.Add(new EMS_SCHEMA_PROPERTY_MAST_NAME
                    {
                        SCHEMAPROPERTYNAMEID = Enumerable.Single<decimal>(Db.Database.Database.SqlQuery<decimal>("select SEQ_EMS_SCHEMA_PROP_MAST_NAME.NEXTVAL from dual")),
                        NAME = name,
                        LASTMODIFIEDDATETIME = sysdate.Value
                    });
                    Db.Database.SaveChanges();
                    nameEntity = Db.Database.EMS_SCHEMA_PROPERTY_MAST_NAME.Single(x => x.NAME == name);
                }
                nameId = nameEntity.SCHEMAPROPERTYNAMEID;
            }

            lock (Db)
            {
                var valueEntity = Db.Database.EMS_SCHEMA_PROPERTY_MAST_VALUE.SingleOrDefault(x => x.SCHEMAPROPERTYNAMEID == nameId && x.SCHEMANAME.ToUpper() == schemaName.ToUpper());
                if (valueEntity == null)
                {
                    Db.Database.EMS_SCHEMA_PROPERTY_MAST_VALUE.Add(new EMS_SCHEMA_PROPERTY_MAST_VALUE
                    {
                        SCHEMAPROPERTYVALUEID = Enumerable.Single<decimal>(Db.Database.Database.SqlQuery<decimal>("select SEQ_EMS_SCHEMA_PROP_MAST_VALUE.NEXTVAL from dual")),
                        SCHEMAPROPERTYNAMEID = nameId,
                        SCHEMANAME = schemaName.ToUpper(),
                        VALUE = value,
                        LASTMODIFIEDDATETIME = sysdate.Value
                    });
                    Db.Database.SaveChanges();
                }
                else if (valueEntity.VALUE != value)
                {
                    valueEntity.VALUE = value;
                    valueEntity.LASTMODIFIEDDATETIME = sysdate.Value;
                    Db.Database.SaveChanges();
                }
            }
        }

        public static DateTime SysDate(this DbSetup Db)
        {
            return Enumerable.Single<DateTime>(Db.Database.Database.SqlQuery<DateTime>("select sysdate from dual"));
        }

        public static void DeleteSeedCapitalIssuance(this DbSetup Db, int id)
        {
            Db.Database.EMS_SEEDCAPITAL_SEC_ISSUE.Remove(Db.Database.EMS_SEEDCAPITAL_SEC_ISSUE.Single(x => x.ID == id));
            Db.Database.SaveChanges();
        }

        public static void DeleteSeedCapitalSecurity(this DbSetup Db, int id)
        {
            Db.Database.SeedCapital.Remove(Db.Database.SeedCapital.Single(x => x.Id == id));
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Returns a FIX Ticker Symbol for the company
        /// </summary>
        /// <returns></returns>
        public static string FixTickerSymbolFromDatabase(this DbSetup db, int ClientCompanyId)
        {
            return
             db.Database.BS__EMS_COMPANIES.Single(x => x.COMPANYID == ClientCompanyId)
                .TICKERSYMBOL;
        }

        /// <summary>
        /// Returns a total number of tokens for the given participant by it's equity holder code 
        /// </summary>
        public static int TotalTokensFromDatabase(this DbSetup db, string equityHolderCode)
        {
            var tokenValueCount = (from e in db.Database.EMS_EQUITYHOLDERS
                                   join q in db.Database.NOTIFICATION_QUEUE on e.EQUITYHOLDERID equals q.EQUITYHOLDERID
                                   join nt in db.Database.NOTIFICATION_TOKENS on q.QUEUEID equals nt.QUEUEID
                                   join t in db.Database.TOKEN_STORE on nt.TOKENSTOREID equals t.TOKENSTOREID
                                   join v in db.Database.TOKEN_VALIDITY on t.TOKENVALIDITYID equals v.TOKENVALIDITYID
                                   where e.EQUITYHOLDERCODE == equityHolderCode
                                   select t.TOKENVALUE).Count();
            return tokenValueCount;
        }

        /// <summary>
        /// Waits until the new token appears in the database 
        /// </summary>
        public static void InvokeAndWaitForNewToken(this DbSetup db, string equityHolderCode, Action requestNewToken)
        {
            var beginningTokenCount = TotalTokensFromDatabase(db, equityHolderCode);
            requestNewToken();

            RetryHelper.Instance
                .Try(() => TotalTokensFromDatabase(db, equityHolderCode))
                .WithTimeLimit(TimeSpan.FromMinutes(15))
                .OnTimeout(j => throw new InvalidOperationException("No new token appeared during the wait."))
                .Until(j => j > beginningTokenCount);
        }

        public static decimal GetTokenStoreIdFromDatabase(this DbSetup db, string equityHolderCode)
        {
            var tokenStoreId = (from e in db.Database.EMS_EQUITYHOLDERS
                                join q in db.Database.NOTIFICATION_QUEUE on e.EQUITYHOLDERID equals q.EQUITYHOLDERID
                                join nt in db.Database.NOTIFICATION_TOKENS on q.QUEUEID equals nt.QUEUEID
                                join t in db.Database.TOKEN_STORE on nt.TOKENSTOREID equals t.TOKENSTOREID
                                join v in db.Database.TOKEN_VALIDITY on t.TOKENVALIDITYID equals v.TOKENVALIDITYID
                                where e.EQUITYHOLDERCODE == equityHolderCode
                                select t.TOKENSTOREID).FirstOrDefault();
            return tokenStoreId;
        }

        public static int GetNumberOfAttemptsFromDatabase(this DbSetup db, string equityHolderCode)
        {
            var tokenStoreId = GetTokenStoreIdFromDatabase(db, equityHolderCode);
            var numberOfAttempts = (from e in db.Database.EMS_EQUITYHOLDERS
                                    join q in db.Database.NOTIFICATION_QUEUE on e.EQUITYHOLDERID equals q.EQUITYHOLDERID
                                    join nt in db.Database.NOTIFICATION_TOKENS on q.QUEUEID equals nt.QUEUEID
                                    join t in db.Database.TOKEN_STORE on nt.TOKENSTOREID equals t.TOKENSTOREID
                                    join v in db.Database.TOKEN_VALIDITY on t.TOKENVALIDITYID equals v.TOKENVALIDITYID
                                    where e.EQUITYHOLDERCODE == equityHolderCode
                                          && t.TOKENSTOREID == tokenStoreId
                                    select t.ATTEMPTS).FirstOrDefault();
            return numberOfAttempts.ToInt();
        }



        /// <summary>
        /// Returns a token value by the equity holder code and token validity code
        /// Possible values for the token validity code:
        /// 1. "Indeterminate" - Token validity has not been determined
        /// 2. "Used" - Token has been used and is no longer valid
        /// 3. "Expired" - Token is expired and is no longer valid, look at "expiration" column in token_store
        /// 4. "MaxAttemptsReached" - Token is no longer valid because the max unsuccessful attempts has been reached
        /// 5. "SystemRevoked" - Token has been revoked by the system and is no longer valid
        /// 6. "ManuallyRevoked" - Token has been manually revoked and is no longer valid
        /// </summary>
        /// <returns></returns>
        public static string GetTokenValueFromDatabase(this DbSetup db, string tokenValidityCode, string equityHolderCode)
        {
            string tokenValue = (from e in db.Database.EMS_EQUITYHOLDERS
                                 join q in db.Database.NOTIFICATION_QUEUE on e.EQUITYHOLDERID equals q.EQUITYHOLDERID
                                 join nt in db.Database.NOTIFICATION_TOKENS on q.QUEUEID equals nt.QUEUEID
                                 join t in db.Database.TOKEN_STORE on nt.TOKENSTOREID equals t.TOKENSTOREID
                                 join v in db.Database.TOKEN_VALIDITY on t.TOKENVALIDITYID equals v.TOKENVALIDITYID
                                 where v.TOKENVALIDITYCODE == tokenValidityCode
                                       && e.EQUITYHOLDERCODE == equityHolderCode
                                 select t.TOKENVALUE).FirstOrDefault();
            return tokenValue;
        }

        /// <summary>
        /// Returns a short token value as int
        /// </summary>
        public static int ShortTokenValueFromDatabase(this DbSetup db, string tokenValidityCode, string equityHolderCode)
        {
            //need to handle strings which start from zero
            string shortTokenValue = GetTokenValueFromDatabase(db, tokenValidityCode, equityHolderCode);
            if (string.IsNullOrEmpty(shortTokenValue) || shortTokenValue.Length > 6)
            {
                throw new InvalidOperationException("Invalid token format or token was not found");
            }

            if (int.TryParse(shortTokenValue, out int shortToken))
            {
                return shortToken;
            }

            throw new InvalidOperationException("Invalid token format. The found token is " + shortTokenValue);
        }

        /// <summary>
        /// Returns a short token value as int
        /// </summary>
        public static int RequestAndGetShortTokenValueFromDatabase(this DbSetup db, string tokenValidityCode, string equityHolderCode, Action requestNewToken)
        {
            InvokeAndWaitForNewToken(db, equityHolderCode, requestNewToken);
            //need to handle strings which start from zero
            string shortTokenValue = GetTokenValueFromDatabase(db, tokenValidityCode, equityHolderCode);
            if (string.IsNullOrEmpty(shortTokenValue) || shortTokenValue.Length > 6)
            {
                throw new InvalidOperationException("Invalid token format or token was not found");
            }

            if (int.TryParse(shortTokenValue, out int shortToken))
            {
                return shortToken;
            }

            throw new InvalidOperationException("Invalid token format. The found token is " + shortTokenValue);
        }

        /// <summary>
        /// Returns a long token value as string
        /// </summary>
        public static string LongTokenValueFromDatabase(this DbSetup db, string tokenValidityCode, string equityHolderCode)
        {
            string tokenValue = GetTokenValueFromDatabase(db, tokenValidityCode, equityHolderCode);
            if (string.IsNullOrEmpty(tokenValue) || tokenValue.Length <= 6)
            {
                return null;
            }
            return tokenValue;
        }

        /// <summary>
        /// Returns a long token value as string
        /// </summary>
        public static string RequestAndGetLongTokenValueFromDatabase(this DbSetup db, string tokenValidityCode, string equityHolderCode, Action requestNewToken)
        {
            InvokeAndWaitForNewToken(db, equityHolderCode, requestNewToken);
            string tokenValue = GetTokenValueFromDatabase(db, tokenValidityCode, equityHolderCode);
            if (string.IsNullOrEmpty(tokenValue) || tokenValue.Length <= 6)
            {
                return null;
            }
            return tokenValue;
        }

        /// <summary>
        /// Deletes all records, which are stored in the TOKEN_STORE table
        /// and belong to the given equity holder
        /// </summary>
        public static void DeleteOnboardingTokens(this DbSetup db, string equityHolderCode)
        {
            var tokenValues = (from e in db.Database.EMS_EQUITYHOLDERS
                               join q in db.Database.NOTIFICATION_QUEUE on e.EQUITYHOLDERID equals q.EQUITYHOLDERID
                               join nt in db.Database.NOTIFICATION_TOKENS on q.QUEUEID equals nt.QUEUEID
                               join t in db.Database.TOKEN_STORE on nt.TOKENSTOREID equals t.TOKENSTOREID
                               where e.EQUITYHOLDERCODE == equityHolderCode
                               select t);
            log.Debug($"Deleting {tokenValues.Count()} items from TOKEN_STORE table where EQUITYHOLDERCODE = {equityHolderCode}");
            db.Database.TOKEN_STORE.RemoveRange(tokenValues);
            db.Database.SaveChanges();
        }

        /// <summary>
        /// Updates the token validity id from Indeterminate to new one for the given equity holder
        /// </summary>
        private static void UpdateTokenValidityId(this DbSetup db, string equityHolderCode, int tokenValidityId)
        {
            string tokenValue = GetTokenValueFromDatabase(db, "Indeterminate", equityHolderCode);
            var tokenRecord = db.Database.TOKEN_STORE.Single(t => t.TOKENVALUE == tokenValue);
            tokenRecord.TOKENVALIDITYID = tokenValidityId;
            db.Database.SaveChanges();
        }

        /// <summary>
        /// Updates the token validity id to "NotValidBefore" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToNotValidBeforeTomorrow(this DbSetup db, string equityHolderCode)
        {
            string tokenValue = GetTokenValueFromDatabase(db, "Indeterminate", equityHolderCode);
            var futureDate = DateTime.Today.AddDays(1);
            var tokenRecord = db.Database.TOKEN_STORE.Single(t => t.TOKENVALUE == tokenValue);
            tokenRecord.NOTVALIDBEFORE = futureDate;
            db.Database.SaveChanges();
        }


        /// <summary>
        /// Updates the token validity id to "Used" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToUsed(this DbSetup db, string equityHolderCode)
        {
            UpdateTokenValidityId(db, equityHolderCode, 2);
        }

        /// <summary>
        /// Updates the token validity id to "Expired" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToExpired(this DbSetup db, string equityHolderCode)
        {
            //UpdateTokenValidityId(db, equityHolderCode, 3);
            var pastDate = DateTime.Today.AddDays(-1);
            string tokenValue = GetTokenValueFromDatabase(db, "Indeterminate", equityHolderCode);
            var tokenRecord = db.Database.TOKEN_STORE.Single(t => t.TOKENVALUE == tokenValue);
            tokenRecord.EXPIRATION = pastDate;
            db.Database.SaveChanges();
        }

        /// <summary>
        /// Updates the token validity id to "MaxAttemptsReached" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToMaxAttemptsReached(this DbSetup db, string equityHolderCode)
        {
            UpdateTokenValidityId(db, equityHolderCode, 4);
        }

        /// <summary>
        /// Updates the token validity id to "SystemRevoked" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToSystemRevoked(this DbSetup db, string equityHolderCode)
        {
            UpdateTokenValidityId(db, equityHolderCode, 5);
        }

        /// <summary>
        /// Updates the token validity id to "ManuallyRevoked" for the given equity holder
        /// </summary>
        public static void ChangeTokenStatusToManuallyRevoked(this DbSetup db, string equityHolderCode)
        {
            UpdateTokenValidityId(db, equityHolderCode, 6);
        }

        /// <summary>
        /// Deletes all records, which are stored in the EMS_SSO_FEDERATIONID_MAP table
        /// and related to the given federationId
        /// </summary>
        public static void DeleteFederationIdFromFederationIdMap(this DbSetup db, string federationId)
        {
            var items = db.Database.EMS_SSO_FEDERATIONID_MAP.Where(x => x.FEDERATIONID == federationId);
            log.Debug($"Deleting {items.Count()} items from EMS_SSO_FEDERATIONID_MAP table where FEDERATIONID = {federationId}");
            db.Database.EMS_SSO_FEDERATIONID_MAP.RemoveRange(items);
            db.Database.SaveChanges();
        }

        /// <summary>
        /// Provides info if a participant account is active for a FIX exercise 
        /// </summary>
        /// <param name="db"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="brokerId"></param>
        /// <param name="roleId"></param>
        /// <param name="shareElection"></param>
        /// <param name="grantPriceMethod"></param>
        /// <param name="taxPaymentMethod"></param>
        /// <returns></returns>
        public static bool IsParticipantAccountExerciseReady(this DbSetup db, int equityHolderId, int brokerId = 101845, int roleId = 6, string shareElection = "SA", string grantPriceMethod = "PROCEEDS", string taxPaymentMethod = "")
        {
            var p1 = new OracleParameter("equityHolderId", equityHolderId);
            var p2 = new OracleParameter("brokerId", brokerId);
            var p3 = new OracleParameter("roleId", roleId);
            var p4 = new OracleParameter("shareElection", shareElection);
            var p5 = new OracleParameter("grantPriceMethod", grantPriceMethod);
            var p6 = new OracleParameter("taxPaymentMethod", taxPaymentMethod);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6 };

            var accountExerciseReadiness = db.Database.Database.SqlQuery<string>(
                "select pkg_ems_fix_support.ispartacctexerciseready(:equityholderid, :brokerid, :roleid, :shareelection, :grantpricemethod, :taxpaymentmethod) as accountexercisereadiness from dual",
                parameters).FirstOrDefault();

            if (accountExerciseReadiness == "Y")
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Returns an account number
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        /// <param name="equityHolderCode"></param>
        /// <param name="brokerId"></param>
        /// <returns></returns>
        public static string GetAccountNumberFromDatabase(this DbSetup db, int companyId, string equityHolderCode, int brokerId = 101845)
        {
            var p1 = new OracleParameter("brokerId", brokerId);
            var p2 = new OracleParameter("companyId", companyId);
            var p3 = new OracleParameter("equityHolderCode", equityHolderCode);

            var parameters = new object[] { p1, p2, p3 };

            var accountNumber = db.Database.Database.SqlQuery<string>(
                "select (f_decrypt(pa.accountnumber)) from ems_participant_advisor pa " +
                "join ems_equityholder e on pa.equityholderid = e.equityholderid " +
                "where pa.brokerid = :brokerId and e.companyid = :companyId and e.equityholdercode = :equityHolderCode",
                parameters).FirstOrDefault();

            return accountNumber;
        }

        /// <summary>
        /// Returns FederationId by the equity holder code
        /// It's important to have TABLENAME == "EMS_EQUITYHOLDER" and FIELDNAME == "EQUITYHOLDERCODE"
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        /// <param name="equityHolderCode"></param>
        /// <param name="providerId"></param>
        /// <returns></returns>
        public static string FederationIdFromDatabase(this DbSetup db, int companyId, string equityHolderCode, int providerId)
        {
            string federationIdValue = (from fm in db.Database.EMS_SSO_FEDERATIONID_MAP
                                        where fm.TABLENAME == "EMS_EQUITYHOLDER"
                                            && fm.FIELDNAME == "EQUITYHOLDERCODE"
                                            && fm.FIELDVALUE == equityHolderCode
                                            && fm.PROVIDERID == providerId
                                            && fm.COMPANYID == companyId
                                        select fm.FEDERATIONID).FirstOrDefault();
            return federationIdValue;
        }

        /// <summary>
        /// Returns feature id by the feature code
        /// </summary>
        /// <param name="db"></param>
        /// <param name="featureCode"></param>
        /// <returns></returns>
        public static decimal FeatureIdFromDatabase(this DbSetup db, string featureCode)
        {
            decimal featureId = (from f in db.Database.EMS_FEATURES
                                 where f.FEATURECODE == featureCode
                                 select f.FEATUREID).FirstOrDefault();
            return featureId;
        }

        /// <summary>
        /// Enables (Y) / Disables (N) a feature by the featureId if the company is associated partner
        /// </summary>
        /// <param name="db"></param>
        /// <param name="featureId"></param>
        /// <param name="enabled"></param>
        /// <param name="companyId"></param>
        public static void ChangeTdaFeature(this DbSetup db, decimal featureId, string enabled, int companyId)
        {
            var partnerFeatureRecord = db.Database.EMS_FEATURE_PARTNER_ISSUERS.Single(t => t.COMPANYID == companyId && t.FEATUREID == featureId);
            partnerFeatureRecord.ENABLED = enabled;
            db.Database.SaveChanges();
        }

        /// <summary>
        /// Enables  the Onboarding feature for a company
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        public static void EnableOnboardingFeature(this DbSetup db, int companyId)
        {
            ChangeTdaFeature(db, 1, "Y", companyId);
        }

        /// <summary>
        /// Enables the Long Shares feature for a company
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        public static void EnableLongSharesFeature(this DbSetup db, int companyId)
        {
            ChangeTdaFeature(db, 2, "Y", companyId);
        }

        /// <summary>
        /// Disables  the Onboarding feature for a company
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        public static void DisableOnboardingFeature(this DbSetup db, int companyId)
        {
            ChangeTdaFeature(db, 1, "N", companyId);
        }

        /// <summary>
        /// Disables the Long Shares feature for a company
        /// </summary>
        /// <param name="db"></param>
        /// <param name="companyId"></param>
        public static void DisableLongSharesFeature(this DbSetup db, int companyId)
        {
            ChangeTdaFeature(db, 2, "N", companyId);
        }

        /// <summary>
        /// Deletes the record in the database in PARTINT_ISSUER table
        /// and in the related EMS_FEATURE_PARTNER_ISSUERS table
        /// TDA partnedId = 10 and was hardcoded for now
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="companyId"></param>
        public static void DeleteTdaIssuerAssociation(this DbSetup Db, int companyId)
        {
            Db.Database.PARTINT_ISSUERS.Remove(Db.Database.PARTINT_ISSUERS.Single(e => e.COMPANYID == companyId && e.PARTNERID == 10));
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Deletes the record in the EMS_FEATURE_PARTNER_ISSUERS table
        /// by the companyId and FeatureId
        /// TDA partnedId = 10 and was hardcoded for now
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="companyId"></param>
        /// <param name="featureId"></param>
        public static void DeleteFeatureRecord(this DbSetup Db, int companyId, decimal featureId)
        {
            Db.Database.EMS_FEATURE_PARTNER_ISSUERS.Remove(Db.Database.EMS_FEATURE_PARTNER_ISSUERS.Single(e => e.COMPANYID == companyId && e.PARTNERID == 10 && e.FEATUREID == featureId));
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Creates a new TDA association record in the database
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="companyId"></param>
        public static void CreateTdaIssuerAssociation(this DbSetup Db, int companyId)
        {
            var partnerId = "10";
            var sql = @"merge into PARTINT_ISSUER
                using DUAL on (partnerId = :partnerId and companyid = :companyid)
                when not matched then insert (partnerId, companyid) 
                values (:partnerId, :companyid)";

            Db.Database.Database.ExecuteSqlCommand(sql, partnerId, companyId);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Creates a new feature enabling record in the database
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="companyId"></param>
        /// <param name="featureId"></param>
        public static void AddFeatureRecord(this DbSetup Db, int companyId, string featureCode)
        {
            var partnerId = "10";
            var enabled = "Y";
            var featureId = FeatureIdFromDatabase(Db, featureCode);
            var sql = @"merge into EMS_FEATURE_PARTNER_ISSUER
                using DUAL on (featureId = :featureId and partnerId = :partnerId and companyId = :companyId and enabled = :enabled)
                when not matched then insert (featureId, partnerId, companyId, enabled) 
                values (:featureId, :partnerId, :companyId, :enabled)";

            Db.Database.Database.ExecuteSqlCommand(sql, featureId, partnerId, companyId, enabled);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Created a new record with the participant account number in the database
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="accountActiveFlag"></param>
        /// <param name="accountNumber"></param>
        public static void AddAccountNumber(this DbSetup Db, string brokerId, int equityHolderId, string accountActiveFlag, string lastModUserId, string accountNumber)
        {
            var lastmoddatetime = DateTime.Today;
            
            var sql = @"merge into ems_participant_advisor
                using DUAL on (brokerId = :brokerId and equityHolderId = :equityHolderId and accountActiveFlag = :accountActiveFlag 
                and lastmoddatetime = :lastmoddatetime and lastModUserId = :lastModUserId and (f_decrypt(accountNumber)) = :accountNumber)
                when not matched then insert (participantAdvisorId, brokerId, equityHolderId, accountActiveFlag, lastmoddatetime, lastModUserId, accountNumber) 
                values (seq_ems_participant_advisor_id.nextval, :brokerId, :equityHolderId, :accountActiveFlag, :lastmoddatetime, :lastModUserId, (f_encrypt(:accountNumber)))";

            Db.Database.Database.ExecuteSqlCommand(sql, brokerId, equityHolderId, accountActiveFlag, lastmoddatetime, lastModUserId, accountNumber);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Created a new record with the participant account number in the database
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="accountActiveFlag"></param>
        /// <param name="accountNumber"></param>
        public static void AddAccountNumber2(this DbSetup Db, string participantAdvisorId, string brokerId, int equityHolderId, string accountActiveFlag, string lastModUserId, string accountNumber)
        {
            var lastmoddatetime = DateTime.Today;

            var sql = @"merge into ems_participant_advisor
                using DUAL on (participantAdvisorId = :participantAdvisorId and brokerId = :brokerId 
                and equityHolderId = :equityHolderId and accountActiveFlag = :accountActiveFlag 
                and lastmoddatetime = :lastmoddatetime and lastModUserId = :lastModUserId and (f_decrypt(accountNumber)) = :accountNumber)
                when not matched then insert (participantAdvisorId, brokerId, equityHolderId, accountActiveFlag, lastmoddatetime, lastModUserId, accountNumber) 
                values (:participantAdvisorId, :brokerId, :equityHolderId, :accountActiveFlag, :lastmoddatetime, :lastModUserId, (f_encrypt(:accountNumber)))";

            Db.Database.Database.ExecuteSqlCommand(sql, participantAdvisorId, brokerId, equityHolderId, accountActiveFlag, lastmoddatetime, lastModUserId, accountNumber);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Returns the LotId by the given exerciseId
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="exerciseId"></param>
        /// <returns></returns>
        public static int LotIdForOptionsFromDatabase(this DbSetup Db, int exerciseId)
        {
            decimal lotIdDb = (from l in Db.Database.EMS_LONG_SHARES_LOTS
                               join e in Db.Database.BS__EMS_STOCK_OPTION_EXERCISES on l.EXERCISEID equals e.EXERCISEID
                               where l.EXERCISEID == exerciseId
                               select l.LOTID).FirstOrDefault();
            int lotId = Convert.ToInt32(lotIdDb);
            return lotId;
        }

        /// <summary>
        /// Returns the object of LotIds
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="allRsTaxableEventIds"></param>
        /// <returns></returns>
        public static IEnumerable<int> AllLotIdsForRsAwardsFromDatabase(this DbSetup Db, IEnumerable<int> allRsTaxableEventIds)
        {
            return allRsTaxableEventIds
                .Select(rsTaxableEventId =>
                    from l in Db.Database.EMS_LONG_SHARES_LOTS
                    join e in Db.Database.EMS_RS_TAXABLE_EVENTS on l.RSTAXABLEEVENTID equals e.RSTAXABLEEVENTID
                    where l.RSTAXABLEEVENTID == rsTaxableEventId
                    select l.LOTID).SelectMany(x => x).Select(x => Convert.ToInt32(x));
        }

        /// <summary>
        /// Returns the LotId by the given employeetransaction id
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="employeeTransactionId"></param>
        /// <returns></returns>
        public static int LotIdForEsppPurchaseFromDatabase(this DbSetup Db, int employeeTransactionId)
        {
            var lotIdDb = (from l in Db.Database.EMS_LONG_SHARES_LOTS
                join e in Db.Database.ESPP_EMPLOYEE_TRANSACTIONS on l.EMPLOYEETRANSACTIONID equals e.EMPLOYEETRANSACTIONID
                               where l.EMPLOYEETRANSACTIONID == employeeTransactionId
                select l.LOTID).FirstOrDefault();
            int lotId = Convert.ToInt32(lotIdDb);
            return lotId;
        }

        /// <summary>
        /// This deletes a sale record to get an ability to delete a lot
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="lotId"></param>
        public static void DeleteLongShareSaleRecord(this DbSetup Db, int lotId)
        {
            var longSareSaleRecords = (from s in Db.Database.EMS_LONG_SHARES_SALE
                                       join sl in Db.Database.EMS_LONG_SHARES_SALE_LOT on s.SALEID equals sl.SALEID
                                       where sl.LOTID == lotId
                                       select s);
            log.Debug($"Deleting {longSareSaleRecords.Count()} items from EMS_LONG_SHARES_SALE table where EMS_LONG_SHARES_SALE_LOT:LOTID = {lotId}");
            Db.Database.EMS_LONG_SHARES_SALE.RemoveRange(longSareSaleRecords);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// This deletes a sale lot record to get an ability to delete a lot
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="lotId"></param>
        public static void DeleteLongShareSaleLotRecord(this DbSetup Db, int lotId)
        {
            var records = (from e in Db.Database.EMS_LONG_SHARES_SALE_LOT where e.LOTID == lotId select e);
            log.Debug($"Deleting {records.Count()} items from EMS_LONG_SHARES_SALE_LOT table where LOTID = {lotId}");
            Db.Database.EMS_LONG_SHARES_SALE_LOT.RemoveRange(records);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// This deletes a LS event log record to get an ability to delete a lot 
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="lotId"></param>
        public static void DeleteLongShareEventLogRecord(this DbSetup Db, int lotId)
        {
            var records = (from e in Db.Database.EMS_LONG_SHARES_EVENT_LOG where e.LOTID == lotId select e);
            log.Debug($"Deleting {records.Count()} items from EMS_LONG_SHARES_EVENT_LOG table where LOTID = {lotId}");
            Db.Database.EMS_LONG_SHARES_EVENT_LOG.RemoveRange(records);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// This deletes a LS event error record to get an ability to delete a lot 
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="lotId"></param>
        public static void DeleteLongShareEventErrorRecord(this DbSetup Db, int lotId)
        {
            var records = (from e in Db.Database.EMS_LONG_SHARES_EVENT_ERRORS where e.LOTID == lotId select e);
            log.Debug($"Deleting {records.Count()} items from EMS_LONG_SHARES_EVENT_ERRORS table where LOTID = {lotId}");
            Db.Database.EMS_LONG_SHARES_EVENT_ERRORS.RemoveRange(records);
            Db.Database.SaveChanges();
        }

        /// <summary>
        /// Deletes a long shares record from the database, to get an ability to delete a transaction, etc.
        /// </summary>
        /// <param name="Db"></param>
        /// <param name="companyId"></param>
        /// <param name="equityHolderId"></param>
        /// <param name="lotId"></param>
        public static void DeleteLongSharesLotRecord(this DbSetup Db, int lotId)
        {
            DeleteLongShareEventErrorRecord(Db, lotId);
            DeleteLongShareEventLogRecord(Db, lotId);
            DeleteLongShareSaleRecord(Db, lotId);
            DeleteLongShareSaleLotRecord(Db, lotId);
            Db.Database.EMS_LONG_SHARES_LOTS.Remove(Db.Database.EMS_LONG_SHARES_LOTS.Single(e => e.LOTID == lotId));
            Db.Database.SaveChanges();
        }

    }
}
