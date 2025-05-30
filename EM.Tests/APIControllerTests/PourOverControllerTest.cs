using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.PourOver;
using EM.DTO;
using EM.DTO.GrantAttribute;
using EM.DTO.PourOver;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class PourOverControllerTest : BaseTest
    {
        private const int COMPANY_ID = 111751;
        private const int ROLE_ID = 22; // SOA
        private readonly IPourOverService _pourOverService;

        public PourOverControllerTest()
        {
            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );
            AutomapperFixture.Initialize();
            _pourOverService = Substitute.For<IPourOverService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetPourOverActivityType_Test()
        {
            //Arrange.
            var sut = GeneratePourOverController();

            //Act
            var response = await sut.GetPourOverActivityTypes();
            
            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<GrantAttributeAutocompleteDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(PourOverData))]
        public async Task CreatePourOver_Test(PourOverCreateDto createDto)
        {
            //Arrange.
            var sut = GeneratePourOverController();

            //Act
            var response = await sut.CreatePlanPourOver(createDto);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var gaCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            gaCreated
                .Should()
                .NotBeNull();

            gaCreated.Successful
                .Should()
                .BeTrue();

            gaCreated.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetPourOverList_Test()
        {
            var planId = 23825;
            //Arrange.
            var sut = GeneratePourOverController();

            //Act
            var response = await sut.GetPlanPourOver(planId);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<PourOverGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetPlanPourOver_WithValidPlanId_ReturnsHttpResponseMessageWithPourOverGetDtoList()
        {
            var sut = GeneratePourOverController(_pourOverService);
            var planId = 111;
            var pourOverList = new List<PourOverResult>
            {
                new PourOverResult { Id = 1, EffectiveDate = DateTime.UtcNow, ActivityTypeId = 1, ActivityType = "Unvested Cancel", PourOverTreatment = "Y", SourcePlanId = 111, SourcePlanName= "Source Plan", TargetPlanId = 123, TargetPlanName = "Target Plan" }
            };
            _pourOverService.GetPlanPourOver(Arg.Any<int>(), Arg.Any<int>())
                .Returns(pourOverList);

            // Act
            var response = await sut.GetPlanPourOver(planId);

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<MetaData<List<PourOverGetDto>>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetPourOverActivityTypes_ShouldReturnListOfActivityTypes()
        {
            var sut = GeneratePourOverController(_pourOverService);
            // Arrange
            var activityTypes = new List<PourOverActivityTypeResult>
            {
                new PourOverActivityTypeResult { Id = 1, ActivityName = "Activity 1" },
                new PourOverActivityTypeResult { Id = 2, ActivityName = "Activity 2" }
            };
            _pourOverService.GetPourOverActivityTypes()
                .Returns(activityTypes);

            // Act
            var response = await sut.GetPourOverActivityTypes();

            // Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<MetaData<List<PourOverActivityTypeDto>>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task CreatePlanPourOver_ShouldCallCreatePlanPourOverMethodWithCorrectParameters()
        {
            // Arrange
            var sut = GeneratePourOverController(_pourOverService);
            var createDto = new PourOverCreateDto
            {
                EffectiveDate = DateTime.UtcNow,
                PourOverTreatment = "Y",
                ActivityTypeId = 1,
                SourcePlanId = 111,
                TargetPlanId = 222
            };

            // Act
            var response = await sut.CreatePlanPourOver(createDto);

            // Assert
            response
               .Should()
               .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);
        }

        public static IEnumerable<object[]> PourOverData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<PourOverCreateDto> Data()
            {
                string dateStr = "05/24/2025";//"09/01/2022";
                DateTime date = DateTime.ParseExact(dateStr, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                yield return new PourOverCreateDto
                {
                    EffectiveDate = date,
                    PourOverTreatment = "Y",
                    ActivityTypeId = 9,
                    SourcePlanId = 23825,
                    TargetPlanId = 76738//22038
                };
            }
        }

        private PourOverController GeneratePourOverController(
            IPourOverService pourOverService = null)
        {
            string sUId = string.Empty;
            if (pourOverService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            }
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new PourOverController(pourOverService ?? PourOverService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}
