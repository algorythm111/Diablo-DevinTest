using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.Services;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using EM.DTO.ParticipantAttribute;
using EM.DTO;

namespace EM.Tests.APIControllerTests
{
    public class ParticipantAttributeMappingControllerTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private readonly IParticipantAttributeMappingService _participantAttributeMappigService;
        public ParticipantAttributeMappingControllerTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeMappigService = Substitute.For<IParticipantAttributeMappingService>();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetParticipantAttributeForAutocomplete_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappigService);
            _participantAttributeMappigService.GetParticipantAttributeForAutocomplete(Arg.Any<int>())
                .Returns(new List<ParticipantAttributeAutoCompleteResult>()
                {
                    new ParticipantAttributeAutoCompleteResult
                    {
                        Name = "PA_Test",
                        AttributeValues = new List<string>()
                        {
                            "T1",
                            "T2"
                        }
                    }

                });

            //Act.
            var response = await sut.GetParticipantAttributeForAutocomplete();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeAutocompleteDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        private ParticipantAttributeMappingController GenerateParticipantAttributeMappingController(
           IParticipantAttributeMappingService participantAttributeMappingService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new ParticipantAttributeMappingController(participantAttributeMappingService ?? ParticipantAttributeMappingService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}
