using System;
using System.Net.Http;
using EM.BusinessLogic.Helpers;
using EM.DTO.Users;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests.SSO
{
    public class StockCrossTests : BaseTest
    {
        public StockCrossTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOStockCrossLoginTest()
        {
            // loginid = CZACHARY, companyid = 152371 (D14) (alimera science), acct# = 79800159
            string issuerCert = "STOCKCRO$$";
            string rawQuery = "account=79800159&rrcode=D14&timestamp=" + DateTime.Now.ToUnixEpochTimeMilliSeconds();
            string hash = new Blowfish(issuerCert).Encipher(rawQuery);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOStockCrossLogin(hash, "127.0.0.1");
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            Assert.Equal("SUCCESS", result.Message);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOStockCrossLoginBadCompanyTest()
        {
            string issuerCert = "STOCKCRO$$";
            string rawQuery = "account=79800159&rrcode=FFF&timestamp=" + DateTime.Now.ToUnixEpochTimeMilliSeconds();
            string hash = new Blowfish(issuerCert).Encipher(rawQuery);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOStockCrossLogin(hash, "127.0.0.1");
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            Assert.Equal("TOKEN_INVALID_1", result.Message);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOStockCrossLoginBadAccountTest()
        {
            string issuerCert = "STOCKCRO$$";
            string rawQuery = "account=foofoofoo&rrcode=D14&timestamp=" + DateTime.Now.ToUnixEpochTimeMilliSeconds();
            string hash = new Blowfish(issuerCert).Encipher(rawQuery);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOStockCrossLogin(hash, "127.0.0.1");
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            Assert.Equal("FEDERATED_USER_NOT_FOUND", result.Message);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOStockCrossLoginBadHashTest()
        {
            // loginid = CZACHARY, companyid = 152371 (D14) (alimera science), acct# = 79800159
            string issuerCert = "wrongcihper!";
            string rawQuery = "account=79800159&rrcode=D14&timestamp=" + DateTime.Now.ToUnixEpochTimeMilliSeconds();
            string hash = new Blowfish(issuerCert).Encipher(rawQuery);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOStockCrossLogin(hash, "127.0.0.1");
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            Assert.Equal("INCORRECT_DATA_FORMAT", result.Message);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void SSOStockCrossOldTokenTest()
        {
            // loginid = CZACHARY, companyid = 152371 (D14) (alimera science), acct# = 79800159
            string issuerCert = "STOCKCRO$$";
            string rawQuery = "account=79800159&rrcode=D14&timestamp=" + DateTime.Now.AddYears(-10).ToUnixEpochTimeMilliSeconds();
            string hash = new Blowfish(issuerCert).Encipher(rawQuery);

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new AccountController(UserRepository, CompanyRepository, LegacyRepository, PathProvider, SiteRepository, SchemaPropertiesRepository,
                FeatureService, FeatureRepository, GetLogger<AccountController>(), UserValidationRepository)
            { ControllerContext = context };


            var response = controller.SSOStockCrossLogin(hash, "127.0.0.1");
            var result = response.Content.ReadAsAsync<SSOSignInResultDTO>().Result;
            Assert.Equal("TOKEN_EXPIRED", result.Message);
        }

    }
}
