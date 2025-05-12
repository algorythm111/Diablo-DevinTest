using EM.BusinessLogic.Interfaces.PourOver;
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

        public static IEnumerable<object[]> PourOverData()
        {
            return Data().Select(d => new object[] { d });
            IEnumerable<PourOverCreateDto> Data()
            {
                string dateStr = "09/01/2022";
                DateTime date = DateTime.ParseExact(dateStr, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                yield return new PourOverCreateDto
                {
                    EffectiveDate = date,
                    IsPourOver = "Y",
                    ActivityTypeId = 1,
                    SourcePlanId = 23825,
                    TargetPlanId = 22038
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
