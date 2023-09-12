using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using EM.BusinessLogic.Users.Enums;
using EM.DTO;
using EM.DTO.Users;
using EM.Entities;
using EM.Entities.Workflow;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class AccountControllerTests : BaseTest
    {
        private int testCompany = 106371; // ABCC Sample Company
        private int testRole = 22; // SOA
        private readonly string _weakPassword = "weak-password";
        private readonly TimeSpan _resetPasswordTTL = TimeSpan.FromHours(24);

        public AccountControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAccountTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetAccount();
            var result = response.Content.ReadAsAsync<MetaData<UserSessionDTO>>().Result.Data;
            SessionScaffolder.CleanupSession(suid);
            Assert.Equal(0, result.Role.Id);
            Assert.Equal(0, result.Company.Id);
            Assert.Equal(suid, result.SUID);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAccountWithRoleTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int roleId = 22;

            // pick a role first
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseRole(roleId);

            // regenerate our context
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetAccount();
            var result = response.Content.ReadAsAsync<MetaData<UserSessionDTO>>().Result.Data;
            SessionScaffolder.CleanupSession(suid);
            Assert.Equal(roleId, result.Role.Id);
            Assert.Equal(suid, result.SUID);
            Assert.Equal(0, result.Company.Id);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAccountWithRoleAndCompanyTest()
        {
            int roleId = 22;
            int companyId = 106371;

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);

            // setup context
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetAccount();
            var result = response.Content.ReadAsAsync<MetaData<UserSessionDTO>>().Result.Data;
            setup.CleanupSession(suid);
            Assert.Equal(roleId, result.Role.Id);
            Assert.Equal(companyId, result.Company.Id);
            Assert.Equal(suid, result.SUID);


        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRolesTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            Assert.NotEmpty(suid);


            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetRoles();
            var result = response.Content.ReadAsAsync<MetaData<List<RoleDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.NotEmpty(result.Data);
            Assert.Contains(result.Data, x => x.Name == "Stock Option Admin");
            Assert.Contains(result.Data, x => x.Name == "Accounting Anonymous");
            Assert.Contains(result.Data, x => x.Name == "HR Admin");
            Assert.Contains(result.Data, x => x.Name == "System Administrator");
            Assert.Contains(result.Data, x => x.Name == "Reports Only");
            Assert.Contains(result.Data, x => x.Name == "Attorney");
            Assert.Contains(result.Data, x => x.Name == "ESPP Plan Admin");
            Assert.Contains(result.Data, x => x.Name == "Broker Integrator");
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompaniesTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);


            // pick a role first
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseRole(testRole.ToInt());

            // regenerate our context
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetCompanies();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = response.Content.ReadAsAsync<MetaData<Dictionary<int, string>>>().Result;
            setup.CleanupSession(suid);

            Assert.NotEmpty(result.Data);
            Assert.True(result.Data.Count > 100);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompaniesNoRoleTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);


            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetCompanies();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = response.Content.ReadAsAsync<MetaData<Dictionary<int, string>>>().Result;
            setup.CleanupSession(suid);

            Assert.Empty(result.Data);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyCompaniesTest()
        {
            int roleId = 230; //csr
            int companyId = 152507; // air bnb

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetProxyCompanies();
            var companies = response.Content.ReadAsAsync<MetaData<Dictionary<int, string>>>().Result.Data;
            setup.CleanupSession(suid);

            Assert.NotEmpty(companies); // we'll have a lot for engr
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyCompaniesBadRoleTest()
        {
            int roleId = 999999; //garbage
            int companyId = 152507; // air bnb
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetProxyCompanies();
            var companies = response.Content.ReadAsAsync<MetaData<Dictionary<int, string>>>().Result.Data;
            setup.CleanupSession(suid);

            Assert.Empty(companies); // we'll have a lot for engr
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyCompaniesBrokerCSRTest()
        {
            int roleId = 240; // broker csr
            int companyId = 101845; // TDA

            // there will be a lot less here
            var setup = SessionScaffolder;
            string loginId = "JTARTAMOSA";
            var suid = setup.DirectSessionGeneration(loginId);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.GetProxyCompanies();
            var companies = response.Content.ReadAsAsync<MetaData<Dictionary<int, string>>>().Result.Data;
            setup.CleanupSession(suid);


            Assert.True(companies.Count >= 17); // might break when staged data changes

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseRoleTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.ChooseRole(testRole.ToInt());
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = response.Content.ReadAsAsync<bool>().Result;

            Assert.True(result);

            using (var db = new OracleContext())
            {

                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);
                Assert.NotNull(session.ROLEID);
                Assert.Equal(testRole, session.ROLEID);
            }

            setup.CleanupSession(suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseRoleSingleCompanyTest()
        {
            var setup = SessionScaffolder;
            int roleId = 2; // employee
            int expectedCompanyId = 106371; // ABCC SAMPLE Company
            string loginId = "HAARON";  //Hank Aaron 
            var suid = setup.DirectSessionGeneration(loginId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.ChooseRole(roleId);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = response.Content.ReadAsAsync<bool>().Result;

            Assert.True(result);

            using (var db = new OracleContext())
            {

                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);
                Assert.NotNull(session.ROLEID);
                Assert.NotNull(session.COMPANYID);
                Assert.Equal(roleId, session.ROLEID);
                Assert.Equal(expectedCompanyId, session.COMPANYID);
            }

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseRoleBadUserTest()
        {
            var setup = SessionScaffolder;
            string loginId = "BRADREYNOLDS";
            var suid = setup.DirectSessionGeneration(loginId);
            int roleThatBradCantAccess = 2;

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.ChooseRole(roleThatBradCantAccess);
            setup.CleanupSession(suid);

            var reason = response.Content.ReadAsStringAsync().Result;
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Contains("You do not have access to this role", reason);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseCompanyTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            controller.ChooseRole(testRole);

            // regenerate our context 
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseCompany(testCompany.ToInt());

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var result = response.Content.ReadAsAsync<bool>().Result;

            // picking a company should still return us a role object to let us know other requirements
            Assert.True(result);


            using (var db = new OracleContext())
            {

                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);
                Assert.NotNull(session.COMPANYID);
                Assert.Equal(testCompany.ToDecimal(), session.COMPANYID);
            }

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseCompanyWrongUserTest()
        {
            var setup = SessionScaffolder;
            string loginId = "BRADREYNOLDS";
            int roleId = 22;
            int companyThatBradCantAccess = 107571; // regal beloitte
            var suid = setup.DirectSessionGeneration(loginId);

            setup.Setup(suid, roleId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseCompany(companyThatBradCantAccess);
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            var reason = response.Content.ReadAsStringAsync().Result;
            Assert.Contains("You do not have access to this company.", reason);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseCompanyNoRoleTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            // regenerate our context 
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseCompany(testCompany.ToInt());
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            var reason = response.Content.ReadAsStringAsync().Result;
            Assert.Contains("You do not have access to this company.", reason);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void LogoutTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.Logout();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);


            response = controller.GetAccount();
            setup.CleanupSession(suid);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);


        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RefreshTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            DateTime start = DateTime.Now;

            Thread.Sleep(2000);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.RefreshOldSite();

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var session = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            setup.CleanupSession(suid);
            Assert.NotNull(session);
            Assert.True(session.LASTMODDATETIME > start);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyCompanyTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseProxyCompany(152507); // Air BnB

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // verify that the session var exists
            using (var db = new OracleContext())
            {
                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);

                var sessionVar = db.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == session.SESSIONID && x.KEY == "PROXY_COMPANYID");
                Assert.NotNull(sessionVar);

                Assert.Equal("152507", sessionVar.VALUE);
            }

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyCompanyNoRoleTest()
        {
            var setup = SessionScaffolder;
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);


            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseProxyCompany(companyId); // Air BnB

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

            // verify that the session var DOES NOT exists
            using (var db = new OracleContext())
            {
                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);

                var sessionVar = db.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == session.SESSIONID && x.KEY == "PROXY_COMPANYID");
                if (sessionVar != null)
                {
                    Assert.NotEqual(companyId.ToString(), sessionVar.VALUE);
                }

            }

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyCompanyNoBaseCompanyTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.ChooseProxyCompany(152507); // Air BnB
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyCompanyWrongRoleTest()
        {
            var setup = SessionScaffolder;
            int roleId = 321; // hr admin
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.ChooseProxyCompany(companyId); // Air BnB

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

            // verify that the session var DOES NOT exists
            using (var db = new OracleContext())
            {
                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);

                var sessionVar = db.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == session.SESSIONID && x.KEY == "PROXY_COMPANYID");
                if (sessionVar != null)
                {
                    Assert.NotEqual("152507", sessionVar.VALUE);
                }

            }

            setup.CleanupSession(suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyEquityHolderTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            int equityHolderId = 3450186; // part of airbnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseProxyCompany(companyId); // Air BnB

            // regenerate our context & pick a proxy equityholder
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.ChooseProxyEquityHolder(equityHolderId); // eqh code = 102665
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            // verify that the session var exists
            using (var db = new OracleContext())
            {
                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);

                var sessionVar = db.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == session.SESSIONID && x.KEY == "PROXY_EQUITYHOLDERID");
                Assert.NotNull(sessionVar);

                Assert.Equal(equityHolderId.ToString(), sessionVar.VALUE);
            }

            setup.CleanupSession(suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChooseProxyEquityHolderFailTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            int equityHolderId = 3169304; // not part of airbnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            controller.ChooseProxyCompany(companyId); // Air BnB

            // regenerate our context & pick a proxy equityholder
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            var response = controller.ChooseProxyEquityHolder(equityHolderId);
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

            // verify that the session var exists
            using (var db = new OracleContext())
            {
                var session = db.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                Assert.NotNull(session);

                var sessionVar = db.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == session.SESSIONID && x.KEY == "PROXY_EQUITYHOLDERID");
                Assert.Null(sessionVar);
            }

            setup.CleanupSession(suid);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHoldersTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseProxyCompany(companyId); // Air BnB

            // get our list of proxies
            string searchTerm = "j";
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetProxyEquityHolders(searchTerm);
            var result = response.Content.ReadAsAsync<MetaData<List<ProxyEquityHolderDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotEmpty(result.Data);
            Assert.Equal(100, result.Data.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHoldersLimitResultsTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseProxyCompany(companyId); // Air BnB

            // get our list of proxies
            string searchTerm = "j";
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetProxyEquityHolders(searchTerm, 5);
            var result = response.Content.ReadAsAsync<MetaData<List<ProxyEquityHolderDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotEmpty(result.Data);
            Assert.Equal(5, result.Data.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHoldersNoResultsTest()
        {
            var setup = SessionScaffolder;
            int roleId = 230; //csr
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseProxyCompany(companyId); // Air BnB

            // get our list of proxies
            string searchTerm = "&420-09%-31-94320jfmojcfj2rcvwwefwfwfwfwfwfwfwfwfwfwf";
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetProxyEquityHolders(searchTerm);
            var result = response.Content.ReadAsAsync<MetaData<List<ProxyEquityHolderDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Empty(result.Data);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHoldersBadRoleTest()
        {
            var setup = SessionScaffolder;
            int roleId = 2; //sysadmin, cant proxy
            int companyId = 152507; // air bnb
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            controller.ChooseProxyCompany(companyId); // Air BnB

            // get our list of proxies
            string searchTerm = "j";
            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var response = controller.GetProxyEquityHolders(searchTerm);
            var result = response.Content.ReadAsAsync<MetaData<List<ProxyEquityHolderDTO>>>().Result;
            setup.CleanupSession(suid);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Empty(result.Data);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void PasswordMustChangeTest()
        {
            var setup = SessionScaffolder;
            // setup the engr account for password must change
            using (var context = new OracleContext())
            {
                var entity = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
                Assert.NotNull(entity);

                entity.PASSWORDMUSTCHANGE = "Y";
                context.SaveChanges();
            }

            // try to do something
            var helper = new TokenGenerator(Database);
            var tokens = helper.GenerateAll();

            // set it back to how it was
            using (var context = new OracleContext())
            {
                var entity = context.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
                Assert.NotNull(entity);

                entity.PASSWORDMUSTCHANGE = "N";
                context.SaveChanges();
            }

            // kicked out?
            Assert.Equal("Password must be changed.", tokens["error_description"]);


        }

        // disabled as this will not work in engineering environments due to lack of SMTP server
        public void ResetPasswordTest()
        {
            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
            Assert.NotNull(entity);
            entity.SSOENABLED = "N";
            entity.ACCOUNTDISABLED = "N";

            Database.SaveChanges();

            var setup = SessionScaffolder;
            string currentPassword = setup.GetPassword("HAARON");

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            string result = controller.ResetPassword("HAARON");
            Assert.Equal("Your password has been reset successfully. A link has been sent to your email address on file.", result);
            //Assert.Equal("An error occurred resetting your password. Please contact your administrator for further assistance.",result);

            // check to see if it was reset, then set it back
            Database.Entry(entity).Reload();
            string resetPassword = setup.GetPassword("HAARON");
            Assert.NotEqual(currentPassword, resetPassword);

            int userid = entity.USERID.ToInt();
            entity.PASSWORDMUSTCHANGE = "N";
            Database.SaveChanges();
            Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT('" + currentPassword + "') WHERE USERID = :USERID", userid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordInvalidIDTest()
        {
            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            string result = controller.ResetPassword("Idontexisthahahahaha");

            Assert.Contains("The Login ID you entered does not match any in our records.", result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordNotAllowedTest()
        {
            // stage the company flag
            var entity = Database.BS__EMS_COMPANIES.FirstOrDefault(x => x.COMPANYID == 106371);
            Assert.NotNull(entity);
            entity.ALLOWPASSWORDRESETONPPTPORTAL = "N";
            Database.SaveChanges();

            var controller = GenerateAccountController();

            string result = controller.ResetPassword("IMUNNS");
            Database.Entry(entity).Reload();
            entity.ALLOWPASSWORDRESETONPPTPORTAL = "Y";
            Database.SaveChanges();

            Assert.Contains("Your password cannot be reset because your company doesn't allow it.", result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordWrongTokenStillSuccess()
        {
            var loginId = "HAARON";
            var token = Guid.NewGuid().ToString();
            var token2 = Guid.NewGuid().ToString();
            var strongPassword = GenerateStrongPassword();

            var result = ResetPassword(loginId, DateTime.UtcNow, strongPassword, strongPassword, token, token2);
            Assert.True(result.IsSuccessStatusCode);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordStrongPasswordChanged()
        {
            var loginId = "HAARON";
            var token = Guid.NewGuid().ToString();
            var strongPassword = GenerateStrongPassword();

            var result = ResetPassword(loginId, DateTime.UtcNow, strongPassword, strongPassword, token, token);
            Assert.True(result.IsSuccessStatusCode);

            string currentPassword = SessionScaffolder.GetPassword("HAARON");
            Assert.Equal(strongPassword, currentPassword);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordWeakPasswordNotChanged()
        {
            var loginId = "HAARON";
            var token = Guid.NewGuid().ToString();

            string oldPassword = SessionScaffolder.GetPassword("HAARON");

            var result = ResetPassword(loginId, DateTime.UtcNow, _weakPassword, _weakPassword, token, token);
            Assert.False(result.IsSuccessStatusCode);

            string currentPassword = SessionScaffolder.GetPassword("HAARON");
            Assert.Equal(oldPassword, currentPassword);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordStrongExpiredPasswordNotChanged()
        {
            var loginId = "HAARON";
            var token = Guid.NewGuid().ToString();
            var strongPassword = GenerateStrongPassword();

            string oldPassword = SessionScaffolder.GetPassword("HAARON");

            var expiredDate = DateTime.UtcNow.Subtract(_resetPasswordTTL).Subtract(TimeSpan.FromMinutes(1));
            var result = ResetPassword(loginId, expiredDate, strongPassword, strongPassword, token, token);
            Assert.False(result.IsSuccessStatusCode);

            string currentPassword = SessionScaffolder.GetPassword("HAARON");
            Assert.Equal(oldPassword, currentPassword);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordNoCompanyTest()
        {
            var controller = GenerateAccountController();

            string result = controller.ResetPassword("KEVANS79");

            Assert.Contains("Your password cannot be reset because we cannot determine which company you are associated with.", result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetPasswordSSOUserTest()
        {
            var pass = SessionScaffolder.GetPassword("HAARON");
            var userid = SessionScaffolder.GetUserId("HAARON");

            try
            {
                // stage the account to be a SSO user
                var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
                Assert.NotNull(entity);
                entity.SSOENABLED = "Y";
                Database.SaveChanges();

                var context = new ContextGenerator().GenerateEmptyControllerContext();
                var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                    FeatureService, FeatureRepository, GetLogger<AccountController>())
                { ControllerContext = context };

                string result = controller.ResetPassword("HAARON");
                Assert.Equal("If you normally login to the Certent site via your broker's website or your employer's intranet site, you are not permitted to login via the Certent site directly.  Please contact your Stock Plan Administrator or Broker for assistance.", result);

                // check to see if it was reset, then set it back
                Database.Entry(entity).Reload();
                entity.SSOENABLED = "N";
                entity.PASSWORDMUSTCHANGE = "N";
                Database.SaveChanges();

            }
            finally
            {
                var reload = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
                Assert.NotNull(reload);
                reload.SSOENABLED = "N";
                reload.PASSWORDMUSTCHANGE = "N";
                reload.PASSWORDMODIFIEDDATE = DateTime.Now;
                reload.PASSWORDMUSTCHANGE = "N";
                Database.SaveChanges();
                Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT('" + pass + "') WHERE USERID = :USERID", userid);
            }


        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChangePasswordTest()
        {
            string loginId = "HAARON";
            var setup = SessionScaffolder;
            int userId = setup.GetUserId(loginId);
            string currentPassword = setup.GetPassword("HAARON");
            string expectedNewPassword = "P@ssword123";

            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == "HAARON");
            Assert.NotNull(entity);
            entity.SSOENABLED = "N";
            entity.ACCOUNTDISABLED = "N";
            Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT('" + currentPassword + "') WHERE USERID = :USERID", userId);
            Database.SaveChanges();

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var dto = new ChangePasswordDTO { LoginId = loginId, OldPassword = currentPassword, NewPassword = expectedNewPassword, ConfirmPassword = expectedNewPassword };
            string resetMessage = controller.ChangePassword(dto).Content.ReadAsStringAsync().Result;

            // check to see if it was reset, then set it back
            Database.Entry(entity).Reload();
            string resetPassword = setup.GetPassword("HAARON");

            int userid = entity.USERID.ToInt();
            entity.PASSWORDMUSTCHANGE = "N";
            Database.SaveChanges();
            Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_USER SET PASSWORD = CRYPT('" + currentPassword + "') WHERE USERID = :USERID", userid);

            Assert.NotEqual(resetPassword, currentPassword);
            Assert.Equal(expectedNewPassword, resetPassword);
            Assert.Equal(PasswordResetResult.Success, resetMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChangePasswordBadUserTest()
        {
            string loginId = ")$0wjhvce@";

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var dto = new ChangePasswordDTO { LoginId = loginId, OldPassword = "hahadontexist", NewPassword = "123", ConfirmPassword = "123" };
            string resetMessage = controller.ChangePassword(dto).Content.ReadAsStringAsync().Result;

            Assert.Equal(PasswordResetResult.NotFound, resetMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChangePasswordBadCurrentPasswordTest()
        {
            string loginId = "HAARON";
            string currentPassword = "wrong!!!";
            string expectedNewPassword = "P@ssword123";

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var dto = new ChangePasswordDTO { LoginId = loginId, OldPassword = currentPassword, NewPassword = expectedNewPassword, ConfirmPassword = expectedNewPassword };
            string resetMessage = controller.ChangePassword(dto).Content.ReadAsStringAsync().Result;

            Assert.Equal(PasswordResetResult.NotFound, resetMessage);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void ChangePasswordMismatchTest()
        {
            string loginId = "HAARON";
            var setup = SessionScaffolder;
            string currentPassword = setup.GetPassword("HAARON");
            string expectedNewPassword = "P@ssword123";

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };
            var dto = new ChangePasswordDTO { LoginId = loginId, OldPassword = currentPassword, NewPassword = expectedNewPassword, ConfirmPassword = "wrong" };
            string resetMessage = controller.ChangePassword(dto).Content.ReadAsStringAsync().Result;

            Assert.Equal(PasswordResetResult.PasswordNotMatch, resetMessage);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AcknowledgeESPPErrorsTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.AcknowledgeESPPErrors();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            int sessionId = setup.GetSessionId(suid);
            var sessionVar = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == sessionId && x.KEY == "SEEN_OP_NOTIFY");
            setup.CleanupSession(suid);

            Assert.NotNull(sessionVar);
            Assert.Equal("Y", sessionVar.VALUE);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AcknowledgeCompanyErrorsTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.AcknowledgeCompanyErrors();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            int sessionId = setup.GetSessionId(suid);
            var sessionVar = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.SESSIONID == sessionId && x.KEY == "SEEN_MKTPRICE_NOTIFY");
            setup.CleanupSession(suid);
            Assert.NotNull(sessionVar);
            Assert.Equal("Y", sessionVar.VALUE);
        }

        // disabling until we can figure out the needed data staging
        public void GetUserMessagesTest()
        {
            throw new NotImplementedException("Requires extensive data setup for this to be testable");

            //var setup = SessionScaffolder;

            //int companyId = 106371; // deluxe corp 
            //int roleId = 22; // soa
            //int userId = setup.GetUserId("ENGR");

            //// setup test broken data
            //int emailid = Database.Database.SqlQuery<int>("SELECT SEQ_EMS_WORKFLOW_EMAIL.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            //var entity = new EMS_WORKFLOW_EMAIL();
            //entity.EMAILID = emailid;
            //entity.COMPANYID = companyId;
            //entity.ROLEID = roleId;
            //entity.EMAILBODYHTML = "test";
            //entity.EMAILFROM = "test";
            //entity.EMAILTO = "test";
            //entity.EMAILBODYTEXT = "test";
            //entity.EMAILSUBJECT = "test from xunit";
            //entity.HASBEENREAD = "N";
            //entity.LASTMODDATETIME = DateTime.Now;
            //entity.MESSAGETYPEID = 2;
            //entity.STATUSCODE = "A";
            //entity.SENDATTEMPTS = 0;
            //entity.SMTPHOSTNAME = "test";
            //entity.SMTPPORTNUM = "test";
            //entity.WORKFLOWQUEUEID = 41263340;
            //entity.USERID = userId;
            //Database.EMS_WORKFLOW_EMAILS.Add(entity);
            //Database.SaveChanges();

            //var suid = setup.DirectSessionGeneration(DefaultUser);
            //
            //setup.Setup(suid, roleId, companyId);
            //var context = new ContextGenerator().GenerateControllerContext(suid);
            //var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository) { ControllerContext = context };

            //var response = controller.GetUserMessages();
            //var result = response.Content.ReadAsAsync<MetaData<List<UserMessageDTO>>>().Result;

            //// cleanup
            //setup.CleanupSession(suid);
            //Database.EMS_WORKFLOW_EMAILS.Remove(entity);
            //Database.SaveChanges();

            //// assert
            //Assert.NotEmpty(result.Data);
            //Assert.Equal(4,result.Data.Count);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUserMessagesWithoutLoginTest()
        {
            var setup = SessionScaffolder;

            int companyId = 106371; // abcc
            int roleId = 22; // soa
            int userId = setup.GetUserId("HAARON");

            // setup test broken data
            int emailid = Database.Database.SqlQuery<decimal>("SELECT SEQ_EMS_WORKFLOW_EMAIL.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            var entity = new EMS_WORKFLOW_EMAIL();
            entity.EMAILID = emailid;
            entity.COMPANYID = companyId;
            entity.ROLEID = roleId;
            entity.EMAILBODYHTML = "test";
            entity.EMAILFROM = "test";
            entity.EMAILTO = "test";
            entity.EMAILBODYTEXT = "test";
            entity.EMAILSUBJECT = "test from xunit";
            entity.HASBEENREAD = "N";
            entity.LASTMODDATETIME = DateTime.Now;
            entity.MESSAGETYPEID = 2;
            entity.STATUSCODE = "A";
            entity.SENDATTEMPTS = 0;
            entity.SMTPHOSTNAME = "test";
            entity.SMTPPORTNUM = "0";
            entity.USERID = userId;
            Database.EMS_WORKFLOW_EMAILS.Add(entity);
            Database.SaveChanges();

            var suid = setup.DirectSessionGeneration(DefaultUser);
            // no scaffolding this ime!
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.GetUserMessages();
            var result = response.Content.ReadAsAsync<MetaData<List<UserMessageDTO>>>().Result;

            // cleanup
            setup.CleanupSession(suid);
            Database.EMS_WORKFLOW_EMAILS.Remove(entity);
            Database.SaveChanges();

            // assert
            Assert.Empty(result.Data);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void MarkUserMessageAsReadTest()
        {
            var setup = SessionScaffolder;

            int companyId = 106371; // abcc
            int roleId = 22; // soa
            int userId = setup.GetUserId("HAARON");

            // setup test broken data
            int emailid = Database.Database.SqlQuery<decimal>("SELECT SEQ_EMS_WORKFLOW_EMAIL.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            var entity = new EMS_WORKFLOW_EMAIL();
            entity.EMAILID = emailid;
            entity.COMPANYID = companyId;
            entity.ROLEID = roleId;
            entity.EMAILBODYHTML = "test";
            entity.EMAILFROM = "test";
            entity.EMAILTO = "test";
            entity.EMAILBODYTEXT = "test";
            entity.EMAILSUBJECT = "test from xunit";
            entity.HASBEENREAD = "N";
            entity.LASTMODDATETIME = DateTime.Now;
            entity.MESSAGETYPEID = 2;
            entity.STATUSCODE = "A";
            entity.SENDATTEMPTS = 0;
            entity.SMTPHOSTNAME = "test";
            entity.SMTPPORTNUM = "0";
            entity.USERID = userId;
            Database.EMS_WORKFLOW_EMAILS.Add(entity);
            Database.SaveChanges();

            var suid = setup.DirectSessionGeneration(DefaultUser);

            setup.Setup(suid, roleId, companyId);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };


            var response = controller.MarkUserMessageAsRead(emailid, userId);
            var result = response.Content.ReadAsAsync<bool>().Result;

            // assert
            Assert.True(result);
            Database.Entry(entity).Reload();
            Assert.NotNull(entity);
            Assert.Equal("Y", entity.HASBEENREAD);

            // cleanup
            setup.CleanupSession(suid);
            Database.EMS_WORKFLOW_EMAILS.Remove(entity);
            Database.SaveChanges();



        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void UXEnabledTrueTest()
        {
            int roleId = 22;
            int companyId = 106371;
            var setup = SessionScaffolder;
            string suid = "";

            // stage the flag
            try
            {
                var entry = Database.BS__EMS_COMPANY_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.COMPANYID == companyId);
                Assert.NotNull(entry);
                entry.USENEWUX = "Y";
                Database.SaveChanges();

                suid = setup.Setup(roleId, companyId);

                var context = new ContextGenerator().GenerateControllerContext(suid);
                var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                    FeatureService, FeatureRepository, GetLogger<AccountController>())
                { ControllerContext = context };

                var response = controller.CheckForUXFlag();
                var result = response.Content.ReadAsAsync<bool>().Result;
                Assert.True(result);

                Database.Entry(entry).Reload();
                entry.USENEWUX = "Y";
                Database.SaveChanges();


            }
            finally
            {
                var newEntry = Database.BS__EMS_COMPANY_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.COMPANYID == companyId);
                newEntry.USENEWUX = "Y";
                Database.SaveChanges();
                setup.CleanupSession(suid);
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UXEnabledFalseTest()
        {
            int roleId = 22;
            int companyId = 106371;
            var setup = SessionScaffolder;
            string suid = "";

            try
            {
                // stage the flag
                var entry = Database.BS__EMS_COMPANY_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.COMPANYID == companyId);
                Assert.NotNull(entry);
                entry.USENEWUX = "N";
                Database.SaveChanges();

                suid = setup.Setup(roleId, companyId);

                var context = new ContextGenerator().GenerateControllerContext(suid);
                var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                    FeatureService, FeatureRepository, GetLogger<AccountController>())
                { ControllerContext = context };

                var response = controller.CheckForUXFlag();
                var result = response.Content.ReadAsAsync<bool>().Result;
                Assert.False(result);

                Database.Entry(entry).Reload();
                entry.USENEWUX = "Y";
                Database.SaveChanges();

            }
            finally
            {
                var newEntry = Database.BS__EMS_COMPANY_ROLES.FirstOrDefault(x => x.ROLEID == roleId && x.COMPANYID == companyId);
                newEntry.USENEWUX = "Y";
                Database.SaveChanges();
                setup.CleanupSession(suid);
            }


        }

        private string GenerateStrongPassword()
        {
            return System.Web.Security.Membership.GeneratePassword(25, 10);
        }

        private HttpResponseMessage ResetPassword(
            string loginId,
            DateTime? tokenGenerateDate,
            string password,
            string confirmPassword,
            string resetSaveToDatabaseToken,
            string resetSendToControllerToken)
        {
            var controller = GenerateAccountController();

            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            entity.RESETPASSWORDKEY = resetSaveToDatabaseToken;
            entity.RESETPASSWORDKEYGENERATEDATE = tokenGenerateDate;
            Database.SaveChanges();

            var model = new ResetPasswordDTO()
            {
                ResetPasswordToken = resetSendToControllerToken,
                LoginId = loginId,
                NewPassword = password,
                ConfirmPassword = confirmPassword,
            };

            return controller.ResetPassword(model);
        }

        private AccountController GenerateAccountController()
        {
            var context = new ContextGenerator().GenerateEmptyControllerContext();

            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>())
            { ControllerContext = context };

            return controller;
        }
    }
}
