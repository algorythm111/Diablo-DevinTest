using System.Collections.Generic;
using System.Net.Http;
using EM.DTO;
using EM.DTO.Users;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class UserAccountControllerTests : BaseTest
    {
        public UserAccountControllerTests()
        {
            AutomapperFixture.Initialize();
        }

        private int testCompany = 153535; // ABCC Sample Company
        private int testRole = 22; // SOA

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetUserAccountDetailsTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), testCompany);

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new UserAccountController(UserRepository) { ControllerContext = context };

            var result = controller.GetUserAccountDetails(10, 1);
            var userAccounts = result.Content.ReadAsAsync<MetaData<List<UserAccountDTO>>>().Result;

            Assert.NotNull(userAccounts);

        }
    }
}