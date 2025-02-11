using EM.BusinessLogic.FieldLevelRestriction.Processors;
using EM.BusinessLogic.Interfaces;
using EM.DTO;
using EM.DTO.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate.Override;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using EM.DTO;
using Newtonsoft.Json;
using EM.DTO.BulkAccountingUpdate;
using EM.DTO.BulkAccountingUpdate.Override;

namespace EM.Tests.APIControllerTests
{
    public class BulkAccountingUpdateControllerTests : BaseTest
    {
        private const long COMPANY_ID = 111751; // AAA Demo Company
        private const int ROLE_ID = 22; // Stock Option Admin

        private readonly IBulkAccountingUpdateService _bulkAccountingUpdateService;
        public BulkAccountingUpdateControllerTests()
        {
            AutomapperFixture.Initialize();
            _bulkAccountingUpdateService = Substitute.For<IBulkAccountingUpdateService>();
        }


        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetExpenseOverrides_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController(_bulkAccountingUpdateService);
            var awardIds = new List<long>() { 1, 2 };
            var optionIds = new List<long>() { 1, 2 };
            var data = new OverrideRequest
            {
                AwardIds = awardIds,
                OptionIds = optionIds
            };
            //Act
            var response = await sut.GetExpenseOverrides(data);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedExpenses = JsonConvert.DeserializeObject<MetaData<List<BulkExpenseOverrideDTO>>>(await response.Content.ReadAsStringAsync());
            fetchedExpenses.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetGrantInfo_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController(_bulkAccountingUpdateService);
            var awardIds = new List<long>() { 1, 2 };
            var optionIds = new List<long>() { 1, 2 };
            var data = new OverrideRequest { 
                AwardIds = awardIds,
                OptionIds = optionIds
            };

            //Act
            var response = await sut.GetGrantInfo(data);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedExpenses = JsonConvert.DeserializeObject<MetaData<List<BulkGrantInfoDTO>>>(await response.Content.ReadAsStringAsync());
            fetchedExpenses.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetServicePeriodOverridesAsync_Test()
        {
            //Arrange.
            var sut = GenerateBulkAccountingUpdateController();
            var awardIds = new long[] { 1, 2 };
            var optionIds = new long[] { 1, 2 };

            //Act
            var response = await sut.GetServicePeriodOverridesAsync(awardIds, optionIds);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var servicePeriodOverride = JsonConvert.DeserializeObject<MetaData<List<ServicePeriodDTO>>>(await response.Content.ReadAsStringAsync());
            servicePeriodOverride.Should().NotBeNull();
        }

        private BulkAccountingUpdateController GenerateBulkAccountingUpdateController(IBulkAccountingUpdateService bulkAccountingUpdateService = null, MaskingHelper maskingHelper = null)
        {
            string sUId = string.Empty;
            if (bulkAccountingUpdateService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, (int)COMPANY_ID);
            }

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new BulkAccountingUpdateController(bulkAccountingUpdateService ?? BulkAccountingUpdateService, maskingHelper ?? MaskingHelper)
            {
                ControllerContext = context
            };

            return controller;
        }
    }
}
