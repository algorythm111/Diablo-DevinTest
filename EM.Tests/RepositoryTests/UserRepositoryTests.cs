using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Users;
using EM.BusinessLogic.Users.Enums;
using EM.Entities;
using EM.Entities.Companies;
using EM.Entities.Helpers;
using EM.Entities.Workflow;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    
    public class UserRepositoryTests : BaseTest
    {
        

        public UserRepositoryTests()
        {
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRoleAccessLevelTest()
        {
            string route = "/API/ACCOUNT/VALIDATION/ERRORCOMPANYACK";
            int role = 22;
            RouteSecurity sec;

            sec = UserRepository.GetRoleAccessLevel(route, role);          

            Assert.Equal(false, sec.CanHttpGet);
            Assert.Equal(false, sec.CanHttpDelete);
            Assert.Equal(false, sec.CanHttpPut);
            Assert.Equal(true, sec.CanHttpPost);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableRolesBySUIDTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var userId = setup.GetUserId("ENGR");

            var roles = UserRepository.GetAvailableRoles(userId);
            setup.CleanupSession(suid);

            // brittle when test data changes
            Assert.Equal(true, roles.Count >= 16);
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableRolesBySUIDFailTest()
        {
            var roles = UserRepository.GetAvailableRoles(-1);

            Assert.Equal(0, roles.Count);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableRolesByLoginTest()
        {
            var roles = UserRepository.GetAvailableRolesByLogin("ENGR");
            var setup = SessionScaffolder;
            int userId = setup.GetUserId("ENGR");

            var companyRoles = Database.BS__EMS_COMPANY_ROLE_USERS.Where(x => x.USERID == userId);
            var directRoles = Database.BS__EMS_USER_ROLES.Where(x => x.USERID == userId);
            var roleIds = companyRoles.Select(x => x.ROLEID).Distinct().ToList();
            roleIds.AddRange(directRoles.Select(x=>x.ROLEID).Distinct().ToList());

            Assert.Equal(roleIds.Distinct().Count(), roles.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableRolesByLoginFailTest()
        {
            var roles = UserRepository.GetAvailableRolesByLogin("renj9g4enj9i4t09845s");
            Assert.Equal(0, roles.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetWebsiteSessionTimeoutTest()
        {
            var suid = DateTime.Now.ToString();
            // setup a session to test with
            using (var context = new OracleContext())
            {
                var securityLevel = 0;
                var p1 = new OracleParameter("SITEID", "4");
                var p2 = new OracleParameter("SUID", suid);
                var p3 = new OracleParameter("URL", "/API/HOME");
                var p4 = new OracleParameter("IPADDRESS", "127.0.0.1");
                var p5 = new OracleParameter("BROWSERINFO", "REDIRECT FROM NEW SITE");
                var p6 = new OracleParameter("USERID", 139135);
                var p7 = new OracleParameter("LOGGEDINFLAG", "Y");
                var p8 = new OracleParameter("SECURITYLEVEL", securityLevel);

                var parameters = new object[] { p1, p2, p3, p4, p5, p6, p7, p8 };

                context.Database.ExecuteSqlCommand(
                        "INSERT INTO BS__EMS_WEB_SITE_SESSION (SessionID, WebSiteLayoutID, SUID, URL, TimeStamp, RemoteIPAddress, BrowserInfo, UserID,LoggedInFlag,SecurityLevel) SELECT SEQ_EMS_WEB_SITE_SESSIONID.NextVal, :SITEID, :SUID, :URL, SYSDATE, :IPADDRESS, :BROWSERINFO, :USERID, :LOGGEDINFLAG, :SECURITYLEVEL FROM DUAL",
                        parameters);
            }


            var timeout = UserRepository.GetWebsiteSessionTimeout("testsuid");
                Assert.Equal(2700, timeout);
            


            // cleanup
            using (var context = new OracleContext())
            {
                var session = context.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
                if (session != null)
                {
                    context.BS__EMS_WEB_SITE_SESSIONS.Remove(session);
                    context.SaveChanges();
                }
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSSOCompanyIDTest()
        {
            string uid = "STOCKCROSS";
            int companyId;

            companyId = UserRepository.GetSSOCompanyID(uid);
            
            Assert.Equal(150737,companyId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSSOProviderTest()
        {
            int companyId = 150737;
            SSOProvider provider;

            provider = UserRepository.GetSSOProvider(companyId);
            

            Assert.Equal("STOCKCRO$$",provider.CertificateString);
            Assert.Equal(SSOEncryptionMethodType.Blowfish,provider.EncryptionMethodType);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ClearSessionEntriesTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            UserRepository.ClearSessionEntries(suid);

            // is the session really gone?
            
            var sessions = Database.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.SUID == suid).ToList();
            setup.CleanupSession(suid);

            Assert.Equal(0,sessions.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRoleByIdTest()
        {
            var roleId = (int)RoleEnum.Stock_Option_Admin;

            var role = UserRepository.GetRoleById(roleId);

            Assert.Equal("Stock Option Admin",role.Name);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRoleByIdFailTest()
        {
            var roleId = -5;

            var role = UserRepository.GetRoleById(roleId);

            Assert.Equal(null, role.Name);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetRoleBySUIDTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            UserRepository.AssignRoleToUser(suid, roleId);

            var actualRole = UserRepository.GetRoleBySUID(suid);
            setup.CleanupSession(suid);

            Assert.Equal(roleId,actualRole.Id);
            Assert.Equal("Stock Option Admin", actualRole.Name);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetParentRoleBySUIDTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.HR_Admin;
            var expectedParentRoleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            UserRepository.AssignRoleToUser(suid, roleId);

            var parentRole = UserRepository.GetParentRoleBySUID(suid);
            setup.CleanupSession(suid);

            Assert.Equal(expectedParentRoleId, parentRole.Id);
            Assert.Equal("Stock Option Admin", parentRole.Name);

            
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyBySUIDTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int companyId = 109671;

            UserRepository.AssignRoleToUser(suid, roleId);
            UserRepository.AssignCompanyToUser(suid, companyId);

            var company = UserRepository.GetCompanyBySUID(suid);
            Assert.Equal(companyId,company.Id);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyCompanyBySUIDTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int companyId = 152507; // airbnb

            UserRepository.AssignRoleToUser(suid, roleId);
            UserRepository.AssignCompanyToUser(suid, companyId);
            LegacyRepository.RegisterSessionVar(suid, "PROXY_COMPANYID", companyId.ToString(CultureInfo.InvariantCulture));

            var proxyCompany = UserRepository.GetProxyCompanyBySUID(suid);
            setup.CleanupSession(suid);

            Assert.Equal(companyId,proxyCompany.Id);
            
        }


        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHolderBySUIDTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int companyId = 152507; // airbnb
            int proxyEqh = 3412466; // owner name = Lucy Li

            UserRepository.AssignRoleToUser(suid, roleId);
            UserRepository.AssignCompanyToUser(suid, companyId);
            LegacyRepository.RegisterSessionVar(suid, "PROXY_COMPANYID", companyId.ToString(CultureInfo.InvariantCulture));
            LegacyRepository.RegisterSessionVar(suid, "PROXY_EQUITYHOLDERID", proxyEqh.ToString(CultureInfo.InvariantCulture));

            var proxy = UserRepository.GetProxyEquityHolderBySUID(suid);
            setup.CleanupSession(suid);

            Assert.Equal(proxyEqh,proxy.Id);
            Assert.Equal(companyId,proxy.CompanyId);

            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetProxyEquityHolderBySUIDFailTest()
        {
            var proxy = UserRepository.GetProxyEquityHolderBySUID("garbage");

            Assert.Equal(0, proxy.Id);
            Assert.Equal(0, proxy.CompanyId);


        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveRefreshTokenTest()
        {
            string dummyToken = "test";
            byte[] dummyData = new byte[5];
    
            var success = UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            Assert.Equal(true,success);

            var existing = Database.EMS_OAUTH_REFRESH_TOKENS.FirstOrDefault(x => x.TOKENID == dummyToken);
            if (existing != null)
            {
                Database.EMS_OAUTH_REFRESH_TOKENS.Remove(existing);
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveRefreshTokenMultipleTest()
        {
            string dummyToken = DateTime.Now.ToString(CultureInfo.InvariantCulture);
            byte[] dummyData = new byte[5];

            var success = UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            Assert.Equal(true, success);
            success = UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            Assert.Equal(true, success);
            success = UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            Assert.Equal(true, success);

            var existing = Database.EMS_OAUTH_REFRESH_TOKENS.Where(x => x.TOKENID == dummyToken).ToList();
            Assert.Equal(1,existing.Count);

            foreach (var token in existing)
            {
                Database.EMS_OAUTH_REFRESH_TOKENS.Remove(token);
                Database.SaveChanges();
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RetrieveRefreshTokenTest()
        {
            string dummyToken = "test";
            byte[] dummyData = new byte[5];
            dummyData[2] = 7;

            UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            var refreshToken = UserRepository.RetrieveRefreshToken(dummyToken);
            Assert.NotEmpty(refreshToken);

            Assert.Equal(7, refreshToken[2]);

            var existing = Database.EMS_OAUTH_REFRESH_TOKENS.FirstOrDefault(x => x.TOKENID == dummyToken);
            Assert.Null(existing);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RetrieveRefreshTokenFailTest()
        {
            string dummyToken = "test";
            byte[] dummyData = new byte[5];
            dummyData[2] = 7;

            UserRepository.SaveRefreshToken(dummyToken, dummyData, DateTime.Now, DateTime.Now.AddSeconds(10));
            var token = UserRepository.RetrieveRefreshToken("hahahahaIdontexist");
            Assert.Equal(null,token);


            var existing = Database.EMS_OAUTH_REFRESH_TOKENS.FirstOrDefault(x => x.TOKENID == dummyToken);
            Assert.NotNull(existing);
            Database.EMS_OAUTH_REFRESH_TOKENS.Remove(existing);
            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetUserRoleTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            
            UserRepository.AssignRoleToUser(suid, roleId);

            // make sure data is wiped, but session is still present
            var success = UserRepository.ResetUserRole(suid);
            Assert.Equal(true,success);

            var existing = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            Assert.NotNull(existing);

            Assert.Equal(null,existing.ROLEID);
            Assert.Equal(0,existing.COMPANYID);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ResetUserRoleFailTest()
        {
            var success = UserRepository.ResetUserRole("garbage");
            Assert.Equal(false, success);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AssignRoleToUserTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var success = UserRepository.AssignRoleToUser(suid, roleId);
            Assert.Equal(true,success);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AssignRoleToUserFailTest()
        {
            var success = UserRepository.AssignRoleToUser("garbagesuid",3);
            Assert.Equal(false, success);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void FindUserSessionBySUIDTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            var session = UserRepository.FindUserSessionDetailBySUID(suid);
            Assert.NotNull(session);
            Assert.Equal(true,session.Id > 0);
            Assert.Equal(false,session.IsEmployeeOnly);
            Assert.Equal(suid,session.SUID);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableProxyEquityHolderIdsTest()
        {
            int proxyCompanyId = 152507; // airbnb

            var ids = UserRepository.GetAvailableProxyEquityHolderIds(proxyCompanyId).ToList();

            Assert.NotEmpty(ids);
            Assert.Equal(true,ids.Count > 2300); // this will break with prod data. need a test company!
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableProxyEquityHolderIdsByBrokerTest()
        {
            var setup = SessionScaffolder;
            int companyId = 101845; // TDA
            int proxyCompanyId = 153148;  //The Joint Corporation
            int userId = setup.GetUserId("ENGR");

            var ids = UserRepository.GetAvailableProxyEquityHolderIdsByBroker(companyId, proxyCompanyId, userId);

            // brittle due to using existing data
            Assert.Equal(true,ids.Count > 24);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AssignCompanyToUserTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            
            int companyId = 152507; // airbnb

            bool success = UserRepository.AssignCompanyToUser(suid, companyId);
            Assert.Equal(true,success);

            var existing = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            Assert.NotNull(existing);
            Assert.Equal(companyId,existing.COMPANYID);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void AssignCompanyToUserFailTest()
        {
            bool success = UserRepository.AssignCompanyToUser("garbagesuid", 106371);
            Assert.Equal(false, success);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableProxyEquityHoldersTest()
        {
            int proxyCompanyId = 152507; // airbnb

            var ids = UserRepository.GetAvailableProxyEquityHolderIds(proxyCompanyId).ToList();
            var equityHolders = UserRepository.GetAvailableProxyEquityHolders(ids, "s", 100);

            Assert.Equal(100,equityHolders.Count);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CheckSSOTest()
        {
            string loginId = "TSINGLETON2";

            // stage the data
            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.NotNull(entity);
            entity.SSOENABLED = "Y";
            Database.SaveChanges();

            var isSso = UserRepository.CheckSSO(loginId);
            Assert.Equal(true, isSso);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CheckNotSSOTest()
        {
            string loginId = "TSINGLETON2";

            // stage the data
            var entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.NotNull(entity);
            entity.SSOENABLED = "N";
            Database.SaveChanges();
            
            var isSso = UserRepository.CheckSSO(loginId);
            Assert.Equal(false, isSso);

            entity = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.NotNull(entity);
            entity.SSOENABLED = "Y";
            Database.SaveChanges();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableCompaniesTest()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var userId = setup.GetUserId("ENGR");

            var count = Database.BS__EMS_COMPANY_ROLE_USERS.Count(x => x.USERID == userId && x.ROLEID == roleId) - 10; // padding for null names

            var companies = UserRepository.GetAvailableCompanies(userId, roleId);
            Assert.NotEmpty(companies);
            Assert.Equal(true, companies.Count > count); 

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableCompaniesFailTest()
        {
            var companies = UserRepository.GetAvailableCompanies(0, 22);
            Assert.Empty(companies);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAvailableProxyCompanies()
        {
            var setup = SessionScaffolder;
            var roleId = (int)RoleEnum.Stock_Option_Admin;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            int companyId = 152507; // airbnb
            setup.Setup(suid, roleId.ToInt(), companyId.ToInt());

            UserRepository.AssignRoleToUser(suid, roleId);

            var companies = UserRepository.GetAvailableProxyCompaniesBySUID(suid, companyId);
            Assert.NotEmpty(companies);
            Assert.Equal(true,companies.Count > 400);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CheckEmployeeRoleTest()
        {
            var setup = SessionScaffolder;
            var loginId = "JDOE155";
            var userId = setup.GetUserId(loginId);
            bool isEmployeeOnly = UserRepository.CheckEmployeeOnlyRole(userId);
            Assert.Equal(true, isEmployeeOnly);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CheckEmployeeRoleNotTrueTest()
        {
            var setup = SessionScaffolder;
            var loginId = "TAUTOMATION";
            var userId = setup.GetUserId(loginId);
            bool isEmployeeOnly = UserRepository.CheckEmployeeOnlyRole(userId);
            Assert.Equal(false, isEmployeeOnly);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void CheckEmployeeRoleFalseTest()
        {
            var setup = SessionScaffolder;
            var loginId = "ENGR";
            var userId = setup.GetUserId(loginId);
            bool isEmployeeOnly = UserRepository.CheckEmployeeOnlyRole(userId);
            Assert.Equal(false, isEmployeeOnly);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ShouldUseLegacyPortalTest()
        {
            var setup = SessionScaffolder;
            int companyId = 139699;
            string loginId = "ENGR";
            var userId = setup.GetUserId(loginId);
            var isLegacy = UserRepository.ShouldUseLegacyPortal(userId, companyId);
            Assert.Equal(true,isLegacy);
        }
          
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ShouldUseLegacyPortalFalseTest()
        {
            var setup = SessionScaffolder;
            int companyId = 106371; // abcc
            string loginId = "ENGR";
            var userId = setup.GetUserId(loginId);
            var isLegacy = UserRepository.ShouldUseLegacyPortal(userId, companyId);
            Assert.Equal(false, isLegacy);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ShouldUseLegacyPortalFirstLoginTest()
        {
            var setup = SessionScaffolder;
            int companyId = 0;
            string loginId = "POGDEN";
            var userId = setup.GetUserId(loginId);
            var isLegacy = UserRepository.ShouldUseLegacyPortal(userId, companyId);
            Assert.Equal(true, isLegacy);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ShouldUseLegacyPortalFalseFirstLoginTest()
        {
            var setup = SessionScaffolder;
            int companyId = 0;
            string loginId = "BSWANSON9";
            var userId = setup.GetUserId(loginId);
            var isLegacy = UserRepository.ShouldUseLegacyPortal(userId, companyId);
            Assert.Equal(false, isLegacy);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetParticipantCompanyIdTest()
        {
            string loginId = "JDOE155";

            var companyId = UserRepository.GetParticipantCompanyId(loginId);
            Assert.Equal(153774, companyId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetParticipantCompanyIdWithMultipleCompaniesTest()
        {
            string loginId = "ENGR";

            var companyId = UserRepository.GetParticipantCompanyId(loginId);
            Assert.Equal(0,companyId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPrivateCertificateTest()
        {
            // stage the DB
            int certId = 999;
            var existing = Database.EMS_SSO_PRIVATE_CERTIFICATES.FirstOrDefault(x => x.PRIVATECERTID == certId);
            if (existing != null)
            {
                Database.EMS_SSO_PRIVATE_CERTIFICATES.Remove(existing);
                Database.SaveChanges();
            }

            var loader = new CertificateLoader();
            var cert = loader.LoadPrivateCertificate();

            var p1 = new OracleParameter("PRIVATECERTID", certId);
            var p2 = new OracleParameter("KEYDATA", cert.RawData);
            var p3 = new OracleParameter("CERTEXPDATE", cert.NotAfter);
            var p4 = new OracleParameter("PASSWORD", "password");
            var parameters = new object[] { p1, p2, p3, p4 };

            Database.Database.ExecuteSqlCommand("INSERT INTO EMS_SSO_PRIVATE_CERTIFICATE (PRIVATECERTID, CERTIFICATETYPE, CERTIFICATEDATA, CERTIFICATEEXPIRATIONDATE, PASSWORD, LASTMODUSERID) VALUES ( :PRIVATECERTID, 'X509', :KEYDATA, :CERTEXPDATE, crypt(:PASSWORD), 0 )", parameters);

            var retrievedCert = UserRepository.GetPrivateCertificate(certId);

            // cleanup
            var entity = Database.EMS_SSO_PRIVATE_CERTIFICATES.FirstOrDefault(x => x.PRIVATECERTID == certId);
            if (entity != null)
            {
                Database.EMS_SSO_PRIVATE_CERTIFICATES.Remove(entity);
                Database.SaveChanges();
            }

            Assert.Equal(cert.RawData,retrievedCert.PrivateKey);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void HasSAMLTokenBeenUsedTest()
        {
            string token = "testToken";

            var hasBeenUsed = UserRepository.HasSAMLTokenBeenUsed(token);
            Assert.Equal(false,hasBeenUsed);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void HasSAMLTokenBeenUsedTrueTest()
        {
            string token = "testToken";

            var newToken = new EMS_SSO_TOKEN_TRACKING();
            newToken.LASTMODDATETIME = DateTime.Now;
            newToken.UNIQUETOKEN = token;
            Database.EMS_SSO_TOKEN_TRACKING.Add(newToken);
            Database.SaveChanges();

            var hasBeenUsed = UserRepository.HasSAMLTokenBeenUsed(token);
            Assert.Equal(true, hasBeenUsed);

            Database.EMS_SSO_TOKEN_TRACKING.Remove(newToken);
            Database.SaveChanges();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SaveSAMLTokenTest()
        {
            //TODO - revisit this
            string token = "savetest";

            var newToken = new EMS_SSO_TOKEN_TRACKING();
            newToken.LASTMODDATETIME = DateTime.Now;
            newToken.UNIQUETOKEN = token;
            Database.EMS_SSO_TOKEN_TRACKING.Add(newToken);
            Database.SaveChanges();

            var tokens = Database.EMS_SSO_TOKEN_TRACKING.Where(x => x.UNIQUETOKEN == token).ToList();
            Assert.Equal(1,tokens.Count);

            Database.EMS_SSO_TOKEN_TRACKING.Remove(newToken);
            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void LookupFederatedLoginIdTest()
        {
            // stage federated data
            string federatedId = "MURPHY_SSO1";
            string providerUniqueId = "QASSOISSUERFEDID";

            string retrivedLoginId = UserRepository.LookupFederatedLoginId(federatedId, providerUniqueId);

            Assert.Equal("EMURPHY_SSO1", retrivedLoginId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void MapFederatedCompanyIdTest()
        {
            string federatedCompanyId = "ABCC1234";
            var companyId = UserRepository.MapFederatedCompanyId(federatedCompanyId);
            Assert.Equal(106371,companyId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void MapFederatedCompanyIdFailTest()
        {
            string federatedCompanyId = "garbagemcgarbagey";
            var companyId = UserRepository.MapFederatedCompanyId(federatedCompanyId);
            Assert.Equal(0, companyId);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void MapFederatedLoginIdTest()
        {
            string federatedUser = "DM6842";
            int companyId = 112892;

            var loginId = UserRepository.MapFederatedLoginId(companyId, federatedUser);
            Assert.Equal("DMOTT3",loginId);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void MapFederatedLoginInByBrokerTest()
        {
            string accountNumber = "J57015307";
            int companyId = 104651;

            string loginId = UserRepository.MapFederatedLoginInByBroker(companyId, accountNumber);
            Assert.Equal("LLOVE-BENNETT20",loginId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void VerifySSOCompanyRelationTest()
        {
            int providerId = 103871;
            int companyId = 107371;

            bool isVerified = UserRepository.VerifySSOCompanyRelation(providerId, companyId);

            Assert.Equal(true, isVerified);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void VerifySSOCompanyRelationFailTest()
        {
            int providerId = 103871;
            int companyId = 152610;

            bool isVerified = UserRepository.VerifySSOCompanyRelation(providerId, companyId);

            Assert.Equal(false, isVerified);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void VerifySSOUserRelationTest()
        {
            string loginId = "SSCHWARTZ130";
            int providerCompanyId = 101845;

            bool isVerified = UserRepository.VerifySSOUserRelation(loginId, providerCompanyId);

            Assert.Equal(true, isVerified);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void VerifySSOUserRelationFailTest()
        {
            string loginId = "LLOVE-BENNETT20";
            int providerCompanyId = 101845;

            bool isVerified = UserRepository.VerifySSOUserRelation(loginId, providerCompanyId);

            Assert.Equal(false, isVerified);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPasswordTest()
        {
            string user = "TAUTOMATION";
            var pass = SessionScaffolder.GetPassword(user);

            var password = UserRepository.GetPassword(user);

            Assert.Equal(pass, password);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSsoUserCompanyRelationsTest()
        {
            string loginId = "SSCHWARTZ130";
            string providerIdentifier = @"http://auth.tdameritrade.com";
            var relations = UserRepository.GetSsoUserCompanyRelations(loginId, providerIdentifier);


            Assert.Equal(0,relations.AdminRoleCount);
            Assert.Equal(1, relations.CompanyCount);
            Assert.Equal(101845, relations.ProviderID);
            Assert.Equal(1, relations.RoleCount);
            Assert.Equal(152610, relations.SingleCompanyID);
            Assert.Equal(2, relations.SingleRoleID);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterSSOSessionTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            string issuer = "http://auth.tdameritrade.com";
            int companyId = 152610;

            var session = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);

            Assert.NotNull(session);
            UserRepository.RegisterSSOSession(suid, issuer, companyId);

            var ssoSession = Database.BS__EMS_WEB_SITE_SESSION_SSO.FirstOrDefault(x => x.SUID == suid);
            Assert.NotNull(ssoSession);

            var user = Database.BS__EMS_USERS.FirstOrDefault(x => x.USERID == session.USERID);
            Assert.NotNull(user);

            Assert.Equal("N",user.PASSWORDMUSTCHANGE);
            Assert.Equal("Y", user.SSOENABLED);

            //if (!user.LOGINID.Equals("ENGR"))
            //{
                user.SSOENABLED = "N";
                Database.SaveChanges();
            //}

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterSSOSessionFailTest()
        {
            string suid = "badsuid";

            UserRepository.RegisterSSOSession(suid, "badissuer", 106371);
            var ssoSession = Database.BS__EMS_WEB_SITE_SESSION_SSO.FirstOrDefault(x => x.SUID == suid);
            Assert.Null(ssoSession);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterManualSessionTest()
        { 
            var setup = new SessionScaffolder();
            string loginId = "LBLACK4";
            var userId = setup.GetUserId(loginId);
            int maxLogins = 10;
            int passwordExpireDays = 9000;
            string ipAddress = "127.0.0.1";

            UserRepository.RegisterManualSession(loginId, maxLogins, passwordExpireDays, ipAddress);

            var session = Database.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.USERID == userId).ToList();
            Assert.NotEmpty(session);

            foreach (var item in session)
            {
                Database.BS__EMS_WEB_SITE_SESSIONS.Remove(item);
                Database.SaveChanges();
            }
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterManualSessionFailTest()
        {
            string loginId = "garbageygarbage"; // userid of 139135 on engspl4
            int maxLogins = 10;
            int passwordExpireDays = 9000;
            string ipAddress = "doiexistnope!";

            UserRepository.RegisterManualSession(loginId, maxLogins, passwordExpireDays, ipAddress);

            var session = Database.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.REMOTEIPADDRESS == ipAddress).ToList();
            Assert.Empty(session);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFailedManualSessionTest()
        {
            string loginId = "ENGR"; // userid of 139135 on engspl4

            UserRepository.UpdateFailedManualSession(loginId,0);

            var user = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.NotNull(user);
            Assert.Equal("Y",user.ACCOUNTDISABLED);

            user.ACCOUNTDISABLED = "N";
            user.UNSUCCESSFULLOGINATTEMPTS = 0;
            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void UpdateFailedManualSessionFailTest()
        {
            string loginId = "garbage"; 

            UserRepository.UpdateFailedManualSession(loginId, 0);

            var user = Database.BS__EMS_USERS.FirstOrDefault(x => x.LOGINID == loginId);
            Assert.Null(user);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void LogoutStaleSSOSessionsTest()
        {
            var setup = SessionScaffolder;
            // engr can't be in the whitelist in ems_app_deployment for this to work
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            string issuer = "http://auth.tdameritrade.com";
            int companyId = 152610;
            int userId = setup.GetUserId("LBLACK4");

            var session = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            Assert.NotNull(session);
            int sessionId = session.SESSIONID.ToInt();
            Assert.Equal("Y",session.LOGGEDINFLAG);

            // fabricate an extra session
            UserRepository.RegisterManualSession("LBLACK4", 10, 9999, "127.0.0.1");

            UserRepository.RegisterSSOSession(suid, issuer, companyId);
            UserRepository.LogoutStaleSSOSessions(suid);

            var otherSessions = Database.BS__EMS_WEB_SITE_SESSIONS.Where(x => x.USERID == userId && x.SESSIONID != sessionId && x.URL == "SSO").ToList();
            Assert.Equal(1,otherSessions.Count(x=>x.LOGGEDINFLAG == "Y"));

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLoginIdByAccountTest()
        {
            string accountNumber = "J57015307";
            int companyId = 104651;

            string loginId = UserRepository.GetLoginIdByAccount(accountNumber, companyId);
            Assert.Equal("LLOVE-BENNETT20", loginId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCommunityEncryptionKeyTest()
        {
            string key = UserRepository.GetCommunityEncryptionKey();

            var entity = Database.EMS_APP_DEPLOYMENTS.FirstOrDefault(x => x.KEYNAME == "COMMUNITY_ENCRYPT_KEY");
            Assert.NotNull(entity);

            Assert.Equal(entity.KEYVALUE,key);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterCommunityUserTest()
        {
            // setup someone who isn't registered with the community already
            int userId = 2; // AARNESPARKS
            int companyId = 8104; // Enterprise Technology Corporation

            var federatedid = UserRepository.RegisterCommunityUser(userId, companyId);

            var entity =
                Database.EMS_SSO_COMMUNITY_USERS.FirstOrDefault(x => x.USERID == userId && x.COMPANYID == companyId);
            Assert.NotNull(entity);
            Assert.Equal(federatedid,companyId);

            Database.EMS_SSO_COMMUNITY_USERS.Remove(entity);
            Database.SaveChanges();

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNetSuiteMappingTest()
        {
            int userId = 2386149; // APETTYJOHN
            int companyId = 138999; // Samson Investment Company
            int roleId = 22; // SOA

            // brittle due to using existing data
            var mapping = UserRepository.GetNetSuiteMapping(userId, roleId, companyId);
            Assert.Equal(1,mapping.MappingCount);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNetSuiteMappingFailTest()
        {
            // garbage data
            int userId = 123456; 
            int companyId = 106371; 
            int roleId = 230; 

            var mapping = UserRepository.GetNetSuiteMapping(userId, roleId, companyId);
            Assert.Equal(0, mapping.MappingCount);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetNetSuiteMappingTest()
        {
            var setup = SessionScaffolder;
            int userId = setup.GetUserId("ENGR");
            int roleId = 22; // soa
            int companyId = 106371; // abcc
            string email = "foo@bar.com";
            string nsRole = "0";

            UserRepository.SetNetSuiteMapping(userId,roleId,companyId,email,nsRole);

            var entity = Database.EMS_SSO_MAPS.FirstOrDefault(x => x.SSOLOGIN == email);
            Assert.NotNull(entity);
            Assert.Equal(companyId,entity.COMPANYID);
            Assert.Equal(roleId, entity.ROLEID);
            Assert.Equal(userId,entity.USERID);

            Database.EMS_SSO_MAPS.Remove(entity);
            Database.SaveChanges();

        }

        // disabled until we can stage data
        public void GetUserMessagesTest()
        {
            // need to get real data here
            //var setup = SessionScaffolder;
            //int userId = setup.GetUserId("ENGR");
            //int companyId = 152681; // deluxe corp
            //int roleId = 22;

            throw new NotImplementedException("Need to stage test data for this");
            //var messages = UserRepository.GetUserMessages(userId, roleId, companyId);

            //Assert.NotEmpty(messages);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void MakeUserMessageAsReadTest()
        {
            var setup = SessionScaffolder;
            int companyId = 106371; // abcc
            int roleId = 22; // soa
            int userId = setup.GetUserId("ENGR"); // engr on engspl4

            // setup test broken data
            int emailId = Database.Database.SqlQuery<decimal>("SELECT SEQ_EMS_WORKFLOW_EMAIL.NEXTVAL FROM DUAL").FirstOrDefault().ToInt();
            var entity = new EMS_WORKFLOW_EMAIL();
            entity.EMAILID = emailId;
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
            Database.Entry(entity).Reload();

            UserRepository.MakeUserMessageAsRead(emailId,userId);

            var workflowItem =
                Database.EMS_WORKFLOW_EMAILS.FirstOrDefault(x => x.EMAILID == emailId && x.USERID == userId);
            Database.Entry(workflowItem).Reload();
            Assert.NotNull(workflowItem);
            Assert.NotNull(workflowItem.HASBEENREAD);
            Assert.Equal(true,workflowItem.HASBEENREAD == "Y");

            Database.EMS_WORKFLOW_EMAILS.Remove(entity);
            Database.SaveChanges();

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetSecurityLevelTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            UserRepository.SetSecurityLevel(suid,2);

            var entity = Database.BS__EMS_WEB_SITE_SESSIONS.FirstOrDefault(x => x.SUID == suid);
            Assert.NotNull(entity);
            int secLevel = (entity.SECURITYLEVEL ?? 0).ToInt();
            Assert.Equal(2, secLevel);
            
            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSecurityLevelTest()
        {
            var setup = SessionScaffolder;
            int userId = setup.GetUserId("TAUTOMATION");
            int roleId = 22;
            int companyId = 153774;

            var securityLevel = UserRepository.GetSecurityLevel(userId, roleId, companyId);
            Assert.Equal(LegacySecurityLevel.ReadWrite,securityLevel);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUserAccountDetailsWithoutUserIdListTest()
        {
            var userAccounts = UserRepository.GetUserAccounts(153774, 1, 1);
            Assert.True(userAccounts.Any());
        }


        private UserAccount GetUserAccountForTesting()
        {
            //var userAccounts = users.Any()
            //    ? UserRepository.GetUserAccountDetails(153535, users, 10, 1)
            //    : UserRepository.GetUserAccountDetails(153535, new List<int>(), 10, 1);
            //var firstUser = userAccounts.Item2?.First();
            //return firstUser;

            var filters = "{\"equityholderCode\":[\"JOMO\"]}";
            var deserializedFilters = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(filters) ??
                          new Dictionary<string, List<string>>();

            var userAccounts = UserRepository.GetUserAccounts(153774, 1, 1, deserializedFilters);
            var firstUser = userAccounts.First();
            return firstUser;

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetUserAccountUnlockTest()
        {

            //initialize translator
            var translator = new UserAccountsYesNoTranslator();
            var firstUser = GetUserAccountForTesting();


            //lock the user
            var entity =
                (Database.BS__EMS_USERS.Where(a => a.USERID == firstUser.Id).Select(a => a)).FirstOrDefault();

            var simpleUserAccounts = new List<SimpleUserAccount>
                {
                    new SimpleUserAccount()
                    {
                        Id = entity.USERID.ToInt(),
                        AccountDisabled = UserAccountsYesNo.No, //set account disabled to no - for unclock
                        PasswordMustChange = translator.TranslateUserAccountsYesNo(entity.PASSWORDMUSTCHANGE),
                        SSOEnabled = translator.TranslateUserAccountsYesNo(entity.SSOENABLED),
                    }
                };

            //unlock
            var result = UserRepository.UpdateUserAccounts(simpleUserAccounts, 153774, 3598903);

            var user = Database.BS__EMS_USERS.First(a => a.USERID == entity.USERID);

            Assert.Equal(user.ACCOUNTDISABLED, "N");

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetLockAccountlockTest()
        {

            //initialize translator
            var translator = new UserAccountsYesNoTranslator();
            var firstUser = GetUserAccountForTesting();

            //lock the user
            var entity =
                (Database.BS__EMS_USERS.Where(a => a.USERID == firstUser.Id).Select(a => a)).FirstOrDefault();

            var simpleUserAccounts = new List<SimpleUserAccount>
                {
                    new SimpleUserAccount()
                    {
                        Id = entity.USERID.ToInt(),
                        AccountDisabled = UserAccountsYesNo.Yes, //set account disabled to yes - for lock
                        PasswordMustChange = translator.TranslateUserAccountsYesNo(entity.PASSWORDMUSTCHANGE),
                        SSOEnabled = translator.TranslateUserAccountsYesNo(entity.SSOENABLED),
                    }
                };

            //lock
            var result = UserRepository.UpdateUserAccounts(simpleUserAccounts, 153774, 3598903);

            var user = Database.BS__EMS_USERS.First(a => a.USERID == entity.USERID);

            Assert.Equal(user.ACCOUNTDISABLED, "Y");

            //reset data
            simpleUserAccounts = new List<SimpleUserAccount>
                {
                    new SimpleUserAccount()
                    {
                        Id = entity.USERID.ToInt(),
                        AccountDisabled = UserAccountsYesNo.No, //set account disabled to yes - for unlock
                        PasswordMustChange = translator.TranslateUserAccountsYesNo(entity.PASSWORDMUSTCHANGE),
                        SSOEnabled = translator.TranslateUserAccountsYesNo(entity.SSOENABLED),
                    }
                };

            //unlock
            result = UserRepository.UpdateUserAccounts(simpleUserAccounts, 153774, 3598903);


        }



        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SetAccountResetTest()
        {

            //initialize translator
            var translator = new UserAccountsYesNoTranslator();
            var firstUser = GetUserAccountForTesting();

            //lock the user
            var entity =
                (Database.BS__EMS_USERS.Where(a => a.USERID == firstUser.Id).Select(a => a)).FirstOrDefault();

            var simpleUserAccounts = new List<SimpleUserAccount>
                {
                    new SimpleUserAccount()
                    {
                        Id = entity.USERID.ToInt(),
                        AccountDisabled = UserAccountsYesNo.Yes, //set account disabled to yes - for lock
                        PasswordMustChange = translator.TranslateUserAccountsYesNo(entity.PASSWORDMUSTCHANGE),
                        SSOEnabled = translator.TranslateUserAccountsYesNo(entity.SSOENABLED),
                    }
                };

            //reset
            var result = UserRepository.ResetUserAccountPassword(simpleUserAccounts, 153774, 3598903, 22);

            var firstUserRessult = GetUserAccountForTesting();

            if (firstUserRessult != null)
            {
                Assert.Equal(firstUserRessult.PasswordModifiedDate, null);
                Assert.Equal(firstUserRessult.PasswordMustChange, UserAccountsYesNo.Yes);
            }

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SendNotificationNewAccountTest()
        {
            //user with id 3581122 - logingid = CANDREWS69
            var firstUser = GetUserAccountForTesting();

            using (var trans = Database.Database.BeginTransaction())
            {
                if (!Database.EMS_WORKFLOW_CONFIGURATIONS.Any())
                {
                    var config = new EMS_WORKFLOW_CONFIGURATION
                    {
                        CONFIGURATIONID = 10001,
                        SMTP_SERVER = "10.10.20.51",
                        STATUSCODE = "A"
                    };

                    Database.EMS_WORKFLOW_CONFIGURATIONS.Add(config);
                }


                //dele emails from v@k.com
                var emails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

                if (emails.Any())
                {
                    Database.EMS_WORKFLOW_EMAILS.RemoveRange(emails);
                }

                

                var user = Database.BS__EMS_USERS.First(a => a.USERID == firstUser.Id);

                if (user != null)
                {
                    //make the user new status
                    user.PASSWORDMUSTCHANGE = "Y";
                    user.PASSWORDNEVEREXPIRES = "Y";
                    user.PASSWORDMODIFIEDDATE = null;
                    user.LASTLOGIN = null;
                }

                Database.SaveChanges();
                trans.Commit();
            }

            //SendNotification<T>(List<int> filterUserIds, int companyId, string fromEmailAddress, string subject, string emailBody, string targetGroup)
            var filterUserIds = new List<int> { firstUser.Id };
            var companyId = (int)firstUser.CompanyId;
            var fromEmailAddress = "v@k.com";
            var subject = "Certent loginID/password change";
            var emailBody = "Dear [[firstname]]," + "<br><br>" + "Your new login/password for the Certent system is [[loginid]]/[[password]]." + "<br><br>" + "Thank you," + "<br><br>" + "Certent Support";
            var targetGroup = "N";

            //send notification
            var result = UserRepository.SendNotification(filterUserIds, companyId, fromEmailAddress,
                subject, emailBody, targetGroup);

            var updatedEemails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

            Assert.True(updatedEemails.Any());

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SendNotificationResetAccountTest()
        {
            //user with id 3581122 - logingid = CANDREWS69
            var firstUser = GetUserAccountForTesting();

            using (var trans = Database.Database.BeginTransaction())
            {
                if (!Database.EMS_WORKFLOW_CONFIGURATIONS.Any())
                {
                    var config = new EMS_WORKFLOW_CONFIGURATION
                    {
                        CONFIGURATIONID = 10001,
                        SMTP_SERVER = "10.10.20.51",
                        STATUSCODE = "A"
                    };

                    Database.EMS_WORKFLOW_CONFIGURATIONS.Add(config);
                }


                //dele emails from v@k.com
                var emails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

                if (emails.Any())
                {
                    Database.EMS_WORKFLOW_EMAILS.RemoveRange(emails);
                }


                var user = Database.BS__EMS_USERS.First(a => a.USERID == firstUser.Id);

                if (user != null)
                {
                    //make the user new status
                    user.PASSWORDMUSTCHANGE = "Y";
                    user.PASSWORDNEVEREXPIRES = "Y";
                    user.PASSWORDMODIFIEDDATE = null;
                    user.LASTLOGIN = DateTime.Now;
                }

                Database.SaveChanges();
                trans.Commit();
            }

            //SendNotification<T>(List<int> filterUserIds, int companyId, string fromEmailAddress, string subject, string emailBody, string targetGroup)
            var filterUserIds = new List<int> {firstUser.Id};
            var companyId = (int)firstUser.CompanyId;
            var fromEmailAddress = "v@k.com";
            var subject = "Certent loginID/password change";
            var emailBody = "Dear [[firstname]]," + "<br><br>" + "Your new login/password for the Certent system is [[loginid]]/[[password]]." + "<br><br>" + "Thank you," + "<br><br>" + "Certent Support";
            var targetGroup = "R";

            //send notification
            var result = UserRepository.SendNotification(filterUserIds, companyId, fromEmailAddress,
                subject, emailBody, targetGroup);

            var updatedEemails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

            Assert.True(updatedEemails.Any());

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SendNotificationBothResetAndNewAccountTest()
        {
            //user with id 3581122 - logingid = CANDREWS69
            var firstUser = GetUserAccountForTesting();

            using (var trans = Database.Database.BeginTransaction())
            {
                if (!Database.EMS_WORKFLOW_CONFIGURATIONS.Any())
                {
                    var config = new EMS_WORKFLOW_CONFIGURATION
                    {
                        CONFIGURATIONID = 10001,
                        SMTP_SERVER = "10.10.20.51",
                        STATUSCODE = "A"
                    };

                    Database.EMS_WORKFLOW_CONFIGURATIONS.Add(config);
                }


                //dele emails from v@k.com
                var emails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

                if (emails.Any())
                {
                    Database.EMS_WORKFLOW_EMAILS.RemoveRange(emails);
                }


                var user = Database.BS__EMS_USERS.First(a => a.USERID == firstUser.Id);

                if (user != null)
                {
                    //make the user new status
                    user.PASSWORDMUSTCHANGE = "Y";
                    user.PASSWORDNEVEREXPIRES = "Y";
                    user.PASSWORDMODIFIEDDATE = null;
                    user.LASTLOGIN = DateTime.Now;
                }

                Database.SaveChanges();
                trans.Commit();
            }

            //SendNotification<T>(List<int> filterUserIds, int companyId, string fromEmailAddress, string subject, string emailBody, string targetGroup)
            var filterUserIds = new List<int> {firstUser.Id};
            var companyId = (int)firstUser.CompanyId;
            var fromEmailAddress = "v@k.com";
            var subject = "Certent loginID/password change";
            var emailBody = "Dear [[firstname]]," + "<br><br>" + "Your new login/password for the Certent system is [[loginid]]/[[password]]." + "<br><br>" + "Thank you," + "<br><br>" + "Certent Support";
            var targetGroup = "B";

            //send notification
            var result = UserRepository.SendNotification(filterUserIds, companyId, fromEmailAddress, subject, emailBody, targetGroup);

            var updatedEemails = Database.EMS_WORKFLOW_EMAILS.Where(a => a.EMAILFROM == "v@k.com");

            Assert.True(updatedEemails.Any());

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void isUserSA()
        {
            int saUser = 3963998;  //3963998 is SOA and SA
            int nonSaUser = 3929556; //3929556 is SOA, but not SA
            var actualSaUser = UserRepository.IsUserSA(saUser);
            var actualNonSaUser = UserRepository.IsUserSA(nonSaUser);

            Assert.True(actualSaUser == true);
            Assert.True(actualNonSaUser == false);
        }
    }
}
