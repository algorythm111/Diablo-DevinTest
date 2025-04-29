using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.Services.Controllers.LogiApiControllers;
using EM.Tests.Helpers;
using NSubstitute;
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
            var response = await ctrl.GetDatasourceSecurityRowFilters(sourceId);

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
        public async Task GetDatasourceSecurityColumnFilters_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            //Act.
            var response = await ctrl.GetDatasourceSecurityColumnFilters(sourceId);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveDatasourceSecurityRowFilters_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            var dto = new LogiRowFilterDto
            {
                Name = "Datasource 1",
                Description = "Desc",
                Restrictions = new List<LogiDatasourceRestriction>
                {
                    new LogiDatasourceRestriction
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
            var response = await ctrl.SaveDatasourceSecurityRowFilters(sourceId, dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SaveDatasourceSecurityColumnFilters_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiDatasourceController();
            var dto = new LogiColumnFilterDto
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
            var response = await ctrl.SaveDatasourceSecurityColumnFilters(sourceId, dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "UnitTest")]
        public async Task RefreshAttributeCubeAndSource_Success()
        {
            // Arrange
            var logiDatasourceService = Substitute.For<ILogiDatasourceService>();
            var ctrl = GenerateLogiDatasourceController(logiDatasourceService);
            var attributeName = "attributeName";
            var isAdded = true;
            var isParticipantAttribute = true;

            // Act
            var response = await ctrl.RefreshAttributeCubeAndSource(attributeName, isAdded, isParticipantAttribute);

            // Assert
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
                new LogiDatasourceController(logiDatasourceService ?? Substitute.For<ILogiDatasourceService>())
                {
                    Request = new System.Net.Http.HttpRequestMessage(),
                    Configuration = new HttpConfiguration()
                };
            controller.Request.Properties.Add("SessionVars", new SessionValues { UserID = 7143439, RoleID = 22 });
            return controller;
        }
    }
}
