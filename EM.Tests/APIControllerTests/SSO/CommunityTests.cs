using System.Net;
using System.Net.Http;
using EM.BusinessLogic.Helpers;
using EM.DTO.Users;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests.SSO
{
    public class CommunityTests : BaseTest
    {
        public CommunityTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityLoggedInTest()
        {
            var setup = SessionScaffolder;
            int roleId = 22; // soa
            int companyId = 106371; // abcc
            string iv = "1234567890123456";
            string key = UserRepository.GetCommunityEncryptionKey();
            string payload = @"returnpath=http://eportal.easiadmin.com/em/api/account/sso/community";
            string encryptedPayload = AES.Encrypt(payload, key, iv);

            // login as engr for ABCC as SOA
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);
            LegacyRepository.RegisterSessionVar(suid, "RETURNURL", encryptedPayload);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOCommunityLogin();
            var result = response.Content.ReadAsAsync<CommunityResponseDTO>().Result;
            setup.CleanupSession(suid);

            Assert.Equal("Success", result.Reason);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityNotLoggedInTest()
        {
            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };
            var response = controller.SSOCommunityLogin();
            var result = response.Content.ReadAsAsync<CommunityResponseDTO>().Result;

            Assert.Equal("Not logged in", result.Reason);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityNoEncryptedPayloadTest()
        {
            var setup = SessionScaffolder;
            int roleId = 22; // soa
            int companyId = 106371; // abcc
            string payload = @"returnpath=http://eportal.easiadmin.com/em/api/account/sso/community";

            // login as engr for ABCC as SOA
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);
            LegacyRepository.RegisterSessionVar(suid, "RETURNURL", payload);

            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOCommunityLogin();
            var result = response.Content.ReadAsAsync<CommunityResponseDTO>().Result;

            Assert.Equal("Not logged in", result.Reason);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityWrongRoleTest()
        {
            var setup = SessionScaffolder;
            string iv = "1234567890123456";
            string key = UserRepository.GetCommunityEncryptionKey();
            string payload = @"returnpath=http://eportal.easiadmin.com/em/api/account/sso/community";
            string encryptedPayload = AES.Encrypt(payload, key, iv);

            // login as a CSR (won't work)
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, 230, 106371);
            LegacyRepository.RegisterSessionVar(suid, "RETURNURL", encryptedPayload);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOCommunityLogin();
            var result = response.Content.ReadAsAsync<CommunityResponseDTO>().Result;
            setup.CleanupSession(suid);

            Assert.Equal("Only SOA is allowed", result.Reason);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityReturnURLNoURLTest()
        {
            var setup = SessionScaffolder;
            int roleId = 22; // soa
            int companyId = 106371; // abcc

            // login as engr for ABCC as SOA
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOCommunityReturnURL();
            var result = response.Content.ReadAsAsync<string>().Result;
            setup.CleanupSession(suid);

            Assert.Equal("", result);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOCommunityReturnURLTest()
        {
            var setup = SessionScaffolder;
            int roleId = 22; // soa
            int companyId = 106371; // abcc
            string iv = "1234567890123456";
            string key = UserRepository.GetCommunityEncryptionKey();
            string payload = @"returnpath=http://google.com";
            string encryptedPayload = AES.Encrypt(payload, key, iv);

            // login as engr for ABCC as SOA
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, roleId, companyId);
            LegacyRepository.RegisterSessionVar(suid, "RETURNURL", encryptedPayload);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var response = controller.SSOCommunityLogin();
            var result = response.Content.ReadAsAsync<CommunityResponseDTO>().Result;
            Assert.Equal("Success", result.Reason);

            // regenerate the context and fish out the URL

            context = new ContextGenerator().GenerateControllerContext(suid);
            controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };

            var newResponse = controller.SSOCommunityReturnURL();
            var newResult = newResponse.Content.ReadAsAsync<string>().Result;

            Assert.Equal(result.ReturnURL, newResult);
            Assert.Equal(HttpStatusCode.OK, newResponse.StatusCode);
        }
    }
}
