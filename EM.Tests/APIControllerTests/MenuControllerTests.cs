using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Menus;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.APIControllerTests
{

    public class MenuControllerTests : BaseTest
    {
        private int _companyId = 106371; // ABCC
        private int _roleId = 22; // SOA

        public MenuControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetSearchNavLinksTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            string searchPrefix = "001";
            int limit = 100;
            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            var response = controller.GetSearchNavLinks(searchPrefix, limit);
            var result = response.Content.ReadAsAsync<MetaData<List<MenuSearchResultDTO>>>().Result;
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotEmpty(result.Data);
            Assert.Equal("Participant Detail: Buddy Holly(00123456): Active, Employee, Non-Director", result.Data[0].NavigationText);

            setup.CleanupSession(suid);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetMenuStructureTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            var result = controller.GetMenuStructure().Content.ReadAsAsync<MetaData<List<MenuItemDTO>>>().Result.Data;

            Assert.Contains(result, x => x.Caption == "Maintenance");
            Assert.Contains(result, x => x.Caption == "Transactions");
            Assert.Contains(result, x => x.Caption == "Reports");
            Assert.Contains(result, x => x.Caption == "Participants");

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNetSuiteMenuLinkTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            string landingUrl = "https://system.na3.netsuite.com/app/crm/support/caselist.nl";

            var response = controller.GetNetSuiteLink();
            string expectedlink =
                @"https://system.na3.netsuite.com/pages/partners/singlesignon.jsp?pid=3434883&pacct=3434883&a=";
            setup.CleanupSession(suid);

            Assert.Contains(expectedlink, response);
            Assert.Contains(landingUrl, response);

        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNetSuiteMenuLinkTestWithLanding()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            string landingUrl = "somesegment";

            var response = controller.GetNetSuiteLink(landingUrl);
            string expectedlink = @"https://system.na3.netsuite.com/pages/partners/singlesignon.jsp?pid=3434883&pacct=3434883&a=";
            setup.CleanupSession(suid);

            Assert.Contains(expectedlink, response);
            Assert.Contains(landingUrl, response);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetHelpMenuLinkTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            var response = controller.GetHelpLink();
            string expectedlink = @"http://help.easiadmin.com/document.php?v=";
            Assert.Contains(expectedlink, response);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetNetsuiteMenuLinkTest()
        {
            MenuItemDTO netsuiteLink = null;
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _roleId, _companyId);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new MenuController(SiteRepository, BrokerRepository,
                FeatureService, FeatureRepository, CompanyRepository, UserRepository)
            { ControllerContext = context };
            var response = controller.GetMenuStructure();

            var menuStructure = controller.GetMenuStructure().Content.ReadAsAsync<
                                MetaData<List<MenuItemDTO>>>().Result.Data;

            string expectedlink = @"https://system.na3.netsuite.com";

            var helpLink = menuStructure.FirstOrDefault(x => x.Caption.ToLower() == "help");
            if (helpLink != null)
            {
                netsuiteLink =
                    helpLink.SubMenuItems.FirstOrDefault(x => x.Caption.ToLower().Trim() == "customer support cases");
            }

            Assert.NotNull(helpLink);
            Assert.NotNull(netsuiteLink);
            Assert.StartsWith(expectedlink, netsuiteLink.Route.ToLower());

            setup.CleanupSession(suid);
        }
    }
}
