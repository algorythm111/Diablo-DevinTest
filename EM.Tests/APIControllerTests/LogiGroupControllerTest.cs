using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.Services;
using EM.DTO.EquityHolderAttribute;
using EM.Services.Controllers;
using EM.Services.Controllers.LogiApiControllers;
using EM.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class LogiGroupControllerTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetHealth_Test()
        {
            //Arrange.
            var sut = GenerateLogiGroupController();

            //Act.
            var response = await sut.DeleteGroupMembers("51332f60-bbf8-4783-abbb-4d18fdc10c90");

            // Assert.


        }


        private LogiGroupController GenerateLogiGroupController(
           ILogiGroupService logiGroupService = null)
        {
            string sUId = string.Empty;
            if (logiGroupService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            }

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new LogiGroupController(logiGroupService ?? LogiGroupService)
                {
                };

            return controller;
        }
    }
}
