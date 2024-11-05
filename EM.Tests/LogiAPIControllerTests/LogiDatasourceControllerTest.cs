using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.Services.Controllers.LogiApiControllers;
using EM.Tests.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiDatasourceControllerTest : BaseTest
    {
        private const string sourceId = "66c5c6b4f65ed107d1202b79";// Replace with original sourceid for correnct result.
        public LogiDatasourceControllerTest()
        {
        }
        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetSecurityIds_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            //Act.
            var response = await ctrl.GetSecurityIds(DatasourceSecurityIdentityType.ALL);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetDatasourceSecurityFilter_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            //Act.
            var response = await ctrl.GetDatasourceSecurityFilter(sourceId);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetDatasourceField_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            //Act.
            var response = await ctrl.GetDatasourceField(sourceId);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task GetDatasourceSecurityFieldForColumn_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            //Act.
            var response = await ctrl.GetDatasourceSecurityFieldForColumn(sourceId);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveDatasourceSecurityFilter_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            var dto = new LogiFilterRequestDto
            {
                Name = "Datasource 1",
                Description = "Desc",
                Restrictions = new List<Restriction>
                {
                    new Restriction
                    {
                        Path = "active",
                        Operation = "IN",
                        Value = new List<string>{ 
                            "Y",
                            "N"
                        },
                        Label = "Active"
                    }
                },
                Sids = new List<Sid>
                {
                    new Sid
                    {
                        Id = "66599a0050e22135fbffbba9",
                        Type = DatasourceSecurityIdentityType.USER.ToString(),
                        Label = "gautam.rakshit"
                    }
                }
            };
            //Act.
            var response = await ctrl.SaveDatasourceSecurityFilter(sourceId, dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveDatasourceSecurityField_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            var dto = new LogiFieldRequestDto
            {
                Name = "Datasource 1",
                Description = "Desc",
                ForbiddenValues = new List<string>
                {
                    "parentroleid",
                    "lastmoddatetime",
                    "proxyequityholderidrequired",
                    "lastmoduserid",
                    "proxycompanyrequired",
                    "standardrole"
                },
                Sids = new List<Sid>
                {
                    new Sid
                    {
                        Id = "96f6eed7-0f60-4f92-ac98-f6836614bfde",
                        Type = DatasourceSecurityIdentityType.GROUP.ToString(),
                        Label = "Group358"
                    }
                }
            };
            //Act.
            var response = await ctrl.SaveDatasourceSecurityField(sourceId, dto);

            // Assert.
            Assert.NotNull(response);

        }

        private LogiDatasourceController GenerateLogiDatasourceController(
          ILogiDatasourceService logiDatasourceService = null)
        {
            string sUId = string.Empty;

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new LogiDatasourceController(logiDatasourceService ?? LogiDatasourceService)
                {
                    Request = new System.Net.Http.HttpRequestMessage(),
                    Configuration = new HttpConfiguration()
                };
            controller.Request.Properties.Add("SessionVars", new SessionValues { UserID = 7143439, RoleID = 22 });
            return controller;
        }
    }
}
