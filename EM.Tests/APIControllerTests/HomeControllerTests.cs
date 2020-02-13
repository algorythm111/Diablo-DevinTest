using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Users;
using EM.Entities.Lookups;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    
    public class HomeControllerTests : BaseTest
    {
        private int _companyId = 106371; // ABCC
        private int _roleId = 22; // SOA

        public HomeControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void HomePageMessageTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider("")) { ControllerContext = context };
            var response = controller.DisplayHomePage();
            var result = response.Content.ReadAsAsync<MetaData<string>>().Result;
            setup.CleanupSession(suid);

            Assert.NotEmpty(result.Data);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetVersionInfoTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider("")) { ControllerContext = context };

            // setup test data
            var entity1 = new EMS_APP_VERSION()
            {
                INSTALL_DATE = DateTime.Now.AddDays(-10),
                NOTES = "Note 1",
                RECTYPE = "B",
                RELEASE_DATE = DateTime.Now.AddDays(-10),
                RELEASE_VERSION = "13.1"
            };
            var entity2 = new EMS_APP_VERSION()
            {
                INSTALL_DATE = DateTime.Now.AddDays(-5),
                NOTES = "Note 2",
                RECTYPE = "B",
                RELEASE_DATE = DateTime.Now.AddDays(-5),
                RELEASE_VERSION = "13.2"
            };
            var entity3 = new EMS_APP_VERSION()
            {
                INSTALL_DATE = DateTime.Now,
                NOTES = "Note 3",
                RECTYPE = "A",
                RELEASE_DATE = DateTime.Now,
                RELEASE_VERSION = "13.3"
            };
            
            Database.EMS_APP_VERSIONS.AddRange(new List<EMS_APP_VERSION>() {entity1, entity2, entity3});
            Database.SaveChanges();

            var response = controller.GetVersionInfo();
            var result = response.Content.ReadAsAsync<MetaData<string>>().Result;
            string versionInfo = result.Data;

            // cleanup
            Database.EMS_APP_VERSIONS.RemoveRange(new List<EMS_APP_VERSION>() { entity1, entity2, entity3 });
            Database.SaveChanges();
            setup.CleanupSession(suid);

            // assert
            Assert.Equal(versionInfo, entity2.RELEASE_VERSION);
            Assert.NotEmpty(versionInfo);
            Assert.NotNull(versionInfo);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSiteConfigurationAnonTest()
        {
            AutomapperFixture.Initialize();
            var context = new ContextGenerator().GenerateEmptyControllerContext();
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider("")) { ControllerContext = context };

            var response = controller.GetSiteConfiguration();
            var result = response.Content.ReadAsAsync<MetaData<SiteSessionConfigDTO>>().Result.Data;

            Assert.Empty(result.CSS);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSiteConfigurationAnonVanityTest()
        {
            var context = new ContextGenerator();
            context.RequestUrl = @"http://comp1.easiadmin.com/foo";
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider(""))
            {
                ControllerContext = context.GenerateEmptyControllerContext()
            };

            var response = controller.GetSiteConfiguration();
            var result = response.Content.ReadAsAsync<MetaData<SiteSessionConfigDTO>>().Result.Data;
            string expectedFile = @"http://comp1.easiadmin.com/images/139981.css"; //QA Channel 1 is the channel partner, QA Company 1 is the company (139957)
            Assert.Equal(1,result.CSS.Count);
            Assert.Equal(expectedFile,result.CSS.First());
        }
        

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSiteConfigurationLoggedInTest()
        {
            var setup = SessionScaffolder;
            int testRole = 22; // soa
            int testcompany = 139957; // QA Company 1
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole, testcompany);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider("")) { ControllerContext = context };

            var response = controller.GetSiteConfiguration();
            var result = response.Content.ReadAsAsync<MetaData<SiteSessionConfigDTO>>().Result.Data;
            setup.CleanupSession(suid);

            string expectedFile = @"http://localtesting/images/139957.css";
            Assert.Equal(2, result.CSS.Count);
            Assert.Equal(expectedFile, result.CSS.First());
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSiteConfigurationLoggedInVanityTest()
        {
            var setup = SessionScaffolder;
            int testRole = 22; // soa
            int testcompany = 139957; // QA Company 1
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole, testcompany);

            var context = new ContextGenerator();
            context.RequestUrl = @"http://comp1.easiadmin.com/foo";
            var controller = new HomeController(SiteRepository, UserRepository, new TestPathProvider(""))
            {
                ControllerContext = context.GenerateControllerContext(suid)
            };

            var response = controller.GetSiteConfiguration();
            var result = response.Content.ReadAsAsync<MetaData<SiteSessionConfigDTO>>().Result.Data;
            setup.CleanupSession(suid);

            // we should not see the vanity channel parter id
            string expectedFile = @"http://comp1.easiadmin.com/images/139957.css";
            Assert.Equal(2, result.CSS.Count);
            Assert.Equal(expectedFile, result.CSS.First());
        }


    }
}
