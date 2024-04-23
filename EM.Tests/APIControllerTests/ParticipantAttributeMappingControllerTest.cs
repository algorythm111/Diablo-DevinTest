using EM.DTO.ParticipantAttribute;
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
using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ParticipantAttributeMappingControllerTest : BaseTest
    {
        private const int CompanyId = 106371; // ABCC Sample Company
        private const int RoleId = 22; // SOA

        private readonly IParticipantAttributeMappingService _participantAttributeMappingService;

        public ParticipantAttributeMappingControllerTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeMappingService = Substitute.For<IParticipantAttributeMappingService>();
        }

       
        [Trait("TestCategory", "IntegrationTest")]
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task GetParticipantAttributeValuesByIdAsync_Test(decimal id)
        {
            // Arrange.
            var participantAttributeValues = new List<ParticipantAttributeParticipantMappingResult>()
            {
                new ParticipantAttributeParticipantMappingResult {EquityHolderId = 1,ParticipantAttributeValue = "xyz"},
                new ParticipantAttributeParticipantMappingResult {EquityHolderId = 2,ParticipantAttributeValue = "abc"}
            };
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);
            _participantAttributeMappingService.GetParticipantAttributeValuesByIdAsync(Arg.Any<decimal>(), Arg.Any<decimal>())
                .Returns(participantAttributeValues);

            //Act.
            var response = await sut.GetParticipantAttributeValuesByIdAsync(id);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var fetchedResults = JsonConvert.DeserializeObject<List<ParticipantAttributeParticipantMappingGetDto>>(await response.Content.ReadAsStringAsync());
            fetchedResults.Should().NotBeNull();
            Assert.Equal(participantAttributeValues[0].EquityHolderId, fetchedResults[0].EquityHolderId);
            Assert.Equal(participantAttributeValues[0].ParticipantAttributeValue, fetchedResults[0].ParticipantAttributeValue);
        }

        private ParticipantAttributeMappingController GenerateParticipantAttributeMappingController(
            IParticipantAttributeMappingService participantAttributeMappingService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, RoleId, CompanyId);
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