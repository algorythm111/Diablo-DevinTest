using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.ParticipantAttribute;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    [Trait("TestCategory", "IntegrationTest")]
    public class ParticipantAttributeControllerTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly ParticipantAttributeController _sut;
        public ParticipantAttributeControllerTest()
        {
            AutomapperFixture.Initialize();
            _sut = GenerateParticipantAttributeController();
        }
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateParticipantAttributeAsyncTest()
        {
            //Arrange.
            var entityToCreate = new ParticipantAttributeCreateDTO
            {
                Name = "Participant Attribute",
                Description = "Participant Attribute Description",
                IsTracked = "Y",
                SecurityMatrixEnabled = "Y",
                Disable = "Y"
            };

            //Act.
            var response = await _sut.CreateParticipantAttributeAsync(entityToCreate);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var paCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paCreated
                .Should()
                .NotBeNull();

            paCreated.Successful
                .Should()
                .BeTrue();

            paCreated.Errors.Count
                .Should()
                .Be(0);

            paCreated.RecordsChanged
                .Should()
                .Be(1);

            paCreated.CreatedIds.Count
                .Should()
                .Be(1);

            paCreated.Messages.Count
                .Should()
                .Be(1);

            paCreated.Messages[0]
                .Should()
                .StartWith("PA_");
        }
        [Fact]
        public async Task GetParticipantAttributes_Test()
        {
            //Act
            var response = await _sut.GetParticipantAttributesAsync();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        private ParticipantAttributeController GenerateParticipantAttributeController(IParticipantAttributeService participantAttributeService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId) ?
                controllerContextGenerator.GenerateEmptyControllerContext() :
                controllerContextGenerator.GenerateControllerContext(sUId);

            var controller = new ParticipantAttributeController(participantAttributeService ?? ParticipantAttributeService)
            {
                ControllerContext = context
            };

            return controller;
        }
    }
}
