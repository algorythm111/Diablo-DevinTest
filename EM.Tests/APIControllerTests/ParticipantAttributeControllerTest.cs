using EM.BusinessLogic.Interfaces.Services;
using EM.BusinessLogic.ParticipantAttribute;
using EM.DTO;
using EM.DTO.ParticipantAttribute;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ParticipantAttributeControllerTest : BaseTest
    {
        private const string NameAlreadyExists = "Participant attribute name already exists.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly IParticipantAttributeService _participantAttributeService;

        public ParticipantAttributeControllerTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeService = Substitute.For<IParticipantAttributeService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_Test(ParticipantAttributeCreateDTO createDto)
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();

            //Act.
            var response = await sut.CreateParticipantAttributeAsync(createDto);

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
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_NameExists_Test(ParticipantAttributeCreateDTO createDto)
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();

            //Act.
            var response = await sut.CreateParticipantAttributeAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var paCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paCreated
                .Should()
                .NotBeNull();

            paCreated.Successful
                .Should()
                .BeFalse();

            paCreated.Errors.Count
                .Should()
                .Be(1);

            paCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetParticipantAttributes_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();

            //Act
            var response = await sut.GetParticipantAttributesAsync();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Theory]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_WithMock_Test(ParticipantAttributeCreateDTO createDto)
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);

            // Mock
            _participantAttributeService.CreateParticipantAttributeAsync(Arg.Any<ParticipantAttributeToCreate>(),
                    Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.CreateParticipantAttributeAsync(createDto);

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
        }

        public static IEnumerable<object[]> ParticipantAttributeData()
        {
            return Data().Select(d => new object[] { d });

            IEnumerable<ParticipantAttributeCreateDTO> Data()
            {
                yield return new ParticipantAttributeCreateDTO
                {
                    Name = "PA",
                    Description = default,
                    IsTracked = "Y",
                    SecurityMatrixEnabled = "N",
                    Disable = "Y"
                };
                yield return new ParticipantAttributeCreateDTO
                {
                    Name = "Participant Attribute",
                    Description = "Participant Attribute Description",
                    IsTracked = "Y",
                    SecurityMatrixEnabled = "Y",
                    Disable = "Y"
                };
                yield return new ParticipantAttributeCreateDTO
                {
                    Name = "Participant Attribute With Empty Description",
                    Description = " ",
                    IsTracked = "N",
                    SecurityMatrixEnabled = "N",
                    Disable = "N"
                };
            }
        }

        private ParticipantAttributeController GenerateParticipantAttributeController(
            IParticipantAttributeService participantAttributeService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new ParticipantAttributeController(participantAttributeService ?? ParticipantAttributeService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}