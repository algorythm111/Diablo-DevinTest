using System.Collections.Generic;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Companies;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class CompanyControllerTests : BaseTest
    {
        public CompanyControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        private int testCompany = 153600;
        private int testRole = 22;

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new CompanyController(CompanyRepository, SeedCapitalRepository, CompanyValidationRepository, null) { ControllerContext = context };

            var response = controller.GetCompany(testCompany);
            var result = response.Content.ReadAsAsync<CompanyDTO>().Result;

            Assert.Equal(result.Id, testCompany);

            setup.CleanupSession(suid);
        }

    }
}
