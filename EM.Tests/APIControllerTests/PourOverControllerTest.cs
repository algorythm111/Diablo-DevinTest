using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.Services;
using EM.DTO.GrantAttribute;
using EM.DTO;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using Newtonsoft.Json;
using NSubstitute;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net;
using System.Web;
using Xunit;
using System.Threading.Tasks;
using FluentAssertions;

namespace EM.Tests.APIControllerTests
{
    public class PourOverControllerTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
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
