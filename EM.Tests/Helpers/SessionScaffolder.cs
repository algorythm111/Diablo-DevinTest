using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Validation;
using EM.Entities;
using EM.Entities.DataAccess;
using EM.Entities.Helpers;
using EM.Entities.Repositories;
using EM.Entities.Repositories.Validation;
using EM.Services.Controllers;
using EM.Utilities.Extensions;
using EM.Utilities.Helpers;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System.Linq;

namespace EM.Tests.Helpers
{
    /// <summary>
    /// Sets up a session and logs you in with a particular company & role
    /// </summary>
    public class SessionScaffolder
    {
        private readonly IOracleContext _oracleContext;
        private readonly IUserRepository _userRepo;
        private readonly ICompanyRepository _companyRepo;
        private readonly ILegacyRepository _legacyRepo;
        private readonly IPathProvider _pathProvider;
        private readonly ISiteRepository _siteRepository;
        private readonly ISchemaPropertiesRepository _schemaPropertiesRepository;
        private readonly IFeatureService _featureService;
        private readonly IFeatureRepository _featureRepository;
        private readonly IUserValidationRepository _userValidationRepository;
        private readonly ILogger<AccountController> _logger;
        private readonly TokenGenerator _generator;

        public SessionScaffolder(
            IOracleContext oracleContext,
            IUserRepository userRepo,
            ICompanyRepository companyRepo,
            ILegacyRepository legacyRepo,
            IPathProvider pathProvider,
            TokenGenerator generator,
            ISiteRepository siteRepo,
            ISchemaPropertiesRepository schemaPropertiesRepository,
            IFeatureService featureService,
            IFeatureRepository featureRepository,
            ILogger<AccountController> logger,
            IUserValidationRepository userValidationRepository)
        {
            _oracleContext = oracleContext;
            _userRepo = userRepo;
            _companyRepo = companyRepo;
            _legacyRepo = legacyRepo;
            _pathProvider = pathProvider;
            _generator = generator;
            _siteRepository = siteRepo;
            _schemaPropertiesRepository = schemaPropertiesRepository;
            _featureService = featureService;
            _featureRepository = featureRepository;
            _logger = logger;
            _userValidationRepository = userValidationRepository;
        }

        public SessionScaffolder()
        {
            _oracleContext = new OracleContext();
            _companyRepo = new CompanyRepository(_oracleContext, new BrokerRepository(_oracleContext), new SchemaPropertiesRepository(_oracleContext), new FeatureRepository(_oracleContext));
            _legacyRepo = new LegacyRepository(_oracleContext);
            _pathProvider = new TestPathProvider("");
            _userRepo = new UserRepository(
                _oracleContext,
                _companyRepo,
                new EquityHolderRepository(
                    _oracleContext, 
                    new BrokerRepository(_oracleContext),
                    new FeatureRepository(_oracleContext),
                    new UserManagementRepository(_oracleContext), 
                    new LongSharesQueryFactory(_oracleContext, new LongSharesEnumTranslator())),
                _legacyRepo,
                new WorkflowRepository(_oracleContext, new ConnectorRepository(_oracleContext)));

            _userValidationRepository = new UserValidationRepository(_oracleContext, _userRepo);
        }

        public string Setup(int roleId, int companyId)
        {
            var loginData = _generator.GenerateAll();
            var suid = loginData["suid"];

            Setup(suid, roleId, companyId);

            return suid;
        }

        public void Setup(string suid, int roleId, int companyId, int proxyCompanyId)
        {
            LoginRole(suid, roleId);
            LoginCompany(suid, companyId);
            LoginProxyCompany(suid, proxyCompanyId);
        }

        public void Setup(string suid, int roleId, int companyId)
        {
            LoginRole(suid, roleId);
            LoginCompany(suid, companyId);
        }

        public void Setup(string suid, int roleId)
        {
            LoginRole(suid, roleId);
        }

        public string DirectSessionGeneration(string userName)
        {
            var suid = SUIDGenerator.GenerateSuid();

            string compUser = userName.ToUpper();
            var userId = _oracleContext.BS__EMS_USERS.Where(x => x.LOGINID == compUser).Select(x => x.USERID).FirstOrDefault();

            var p1 = new OracleParameter("SITEID", "4");
            var p2 = new OracleParameter("SUID", suid);
            var p3 = new OracleParameter("URL", "unit testing");
            var p4 = new OracleParameter("IPADDRESS", "255.255.255.255");
            var p5 = new OracleParameter("BROWSERINFO", "unit testing");
            var p6 = new OracleParameter("USERID", userId);
            var p7 = new OracleParameter("LOGGEDINFLAG", "Y");
            var p8 = new OracleParameter("SECURITYLEVEL", 10);

            var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

            // must use raw SQL as we are calling a sequence incrementer which EF doesn't support
            _oracleContext.Database.ExecuteSqlCommand(
                "INSERT INTO BS__EMS_WEB_SITE_SESSION (SessionID, WebSiteLayoutID, SUID, URL, TimeStamp, RemoteIPAddress, BrowserInfo, UserID,LoggedInFlag,SecurityLevel) SELECT SEQ_EMS_WEB_SITE_SESSIONID.NextVal, :SITEID, :SUID, :URL, SYSDATE, :IPADDRESS, :BROWSERINFO, :USERID, :LOGGEDINFLAG, :SECURITYLEVEL FROM DUAL",
                parameters);


            return suid;
        }

        public void CleanupSession(string suid)
        {

            var session = _oracleContext.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            if (session != null)
            {
                var sessionVars =
                _oracleContext.BS__EMS_WEB_SITE_SESSION_VARS.Where(x => x.SESSIONID == session.SESSIONID).ToList();
                foreach (var item in sessionVars)
                {
                    _oracleContext.BS__EMS_WEB_SITE_SESSION_VARS.Remove(item);
                }
                _oracleContext.BS__EMS_WEB_SITE_SESSIONS.Remove(session);
            }


            var ssoSessions = _oracleContext.BS__EMS_WEB_SITE_SESSION_SSO.Where(x => x.SUID == suid).ToList();
            foreach (var ssoSession in ssoSessions)
            {
                _oracleContext.BS__EMS_WEB_SITE_SESSION_SSO.Remove(ssoSession);
            }

            _oracleContext.SaveChanges();

        }

        public string GetPassword(string loginId)
        {
            var password = _oracleContext.Database.SqlQuery<string>("SELECT DECRYPT(PASSWORD) FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID", loginId.ToUpper()).FirstOrDefault();
            return password;

        }
        public void UpdateUser(string loginId)
        {
            _oracleContext.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET ACCOUNTDISABLED = 'N' WHERE UPPER(LOGINID) = :LOGINID  ", loginId.ToUpper());

        }
        public int UpdateCompanyInfo(string loginId)
        {
            int contactInfoId = _oracleContext.Database.SqlQuery<int>("SELECT CONTACTINFOID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID", loginId.ToUpper()).FirstOrDefault();

            _oracleContext.Database.ExecuteSqlCommand("UPDATE BS__EMS_CONTACT_INFO SET COMPANYID = 8104 , EMAILADDRESS = 'RAJUL.LEUVA@CERTENT.COM' WHERE CONTACTINFOID = :ContactInfoID", contactInfoId);

            return contactInfoId;

        }

        public int GetUserId(string loginId)
        {
            var userId = _oracleContext.Database.SqlQuery<decimal>("SELECT USERID FROM BS__EMS_USER WHERE UPPER(LOGINID) = :LOGINID", loginId.ToUpper()).FirstOrDefault();
            return userId.ToInt();
        }

        public int GetUserIdBySuid(string suid)
        {
            var userId = _oracleContext.Database.SqlQuery<decimal>("SELECT USERID FROM BS__EMS_WEB_SITE_SESSION WHERE UPPER(SUID) = :SUID", suid.ToUpper()).FirstOrDefault();
            return userId.ToInt();
        }

        public int GetSessionId(string suid)
        {

            var userId = _oracleContext.Database.SqlQuery<decimal>("SELECT SESSIONID FROM BS__EMS_WEB_SITE_SESSION WHERE SUID = :SUID", suid).FirstOrDefault();
            return userId.ToInt();

        }

        private void LoginRole(string suid, int roleId)
        {
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(_userRepo, _companyRepo, _legacyRepo, _pathProvider, _siteRepository, _schemaPropertiesRepository,
                _featureService, _featureRepository, _logger, _userValidationRepository)
            { ControllerContext = context };
            controller.ChooseRole(roleId);

        }

        private void LoginCompany(string suid, int companyId)
        {
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(_userRepo, _companyRepo, _legacyRepo, _pathProvider, _siteRepository, _schemaPropertiesRepository,
                _featureService, _featureRepository, _logger, _userValidationRepository)
            { ControllerContext = context };
            controller.ChooseCompany(companyId);
        }

        private void LoginProxyCompany(string suid, int proxyCompanyId)
        {
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(_userRepo, _companyRepo, _legacyRepo, _pathProvider, _siteRepository, _schemaPropertiesRepository,
                _featureService, _featureRepository, _logger, _userValidationRepository)
            { ControllerContext = context };
            controller.ChooseProxyCompany(proxyCompanyId);
        }


    }
}
