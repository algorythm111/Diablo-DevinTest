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
using System;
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
        private const string InvalidCreateParam = "Invalid request.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int PARTICIPANTATTRIBUTEID = 1;

        private readonly IParticipantAttributeService _participantAttributeService;

        public ParticipantAttributeControllerTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeService = Substitute.For<IParticipantAttributeService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(ParticipantAttributeData))]
        public async Task CreateParticipantAttributeAsync_Test(ParticipantAttributeCreateDto createDto)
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
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateParticipantAttributeAsync_NameExists_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new ParticipantAttributeCreateDto
            {
                Name = participantAttribute.Name,
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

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
        public async Task CreateParticipantAttributeAsync_NameExists_LowerCase_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new ParticipantAttributeCreateDto
            {
                Name = participantAttribute.Name.ToLower(),
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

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
        public async Task CreateParticipantAttributeAsync_NameExists_UpperCase_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new ParticipantAttributeCreateDto
            {
                Name = participantAttribute.Name.ToUpper(),
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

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
        [Fact]
        public async Task CreateParticipantAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);

            //Act.
            var response = await sut.CreateParticipantAttributeAsync(default);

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
                .Be(InvalidCreateParam);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateParticipantAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);

            //Act.
            var response = await sut.UpdateParticipantAttributeAsync(default);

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
                .Be(InvalidCreateParam);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateParticipantAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);
            var updateDto = new ParticipantAttributeUpdateDto()
            {
                Id = PARTICIPANTATTRIBUTEID,
                Name = "PA_Test",
                IsTracked = false,
                Disable = false,
                SecurityMatrixEnabled = false
            };
            var paUpdateBo = new ParticipantAttributeToUpdate()
            {
                Id = PARTICIPANTATTRIBUTEID,
                Name = "PA_Test",
                IsTracked = false,
                Disable = false,
                SecurityMatrixEnabled = false
            };

            paUpdateBo.UpdateAsync(_participantAttributeService, Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.UpdateParticipantAttributeAsync(updateDto);

            // Assert.
            var paUpdate = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paUpdate
                .Should()
                .NotBeNull();

            paUpdate.Successful
                .Should()
                .BeTrue();

            paUpdate.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateParticipantDisplayOrderAsync_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);
            var updateDto = new List<ParticipantAttributeDisplayOrderUpdateDTO>{
                new ParticipantAttributeDisplayOrderUpdateDTO()
                {
                    Id = PARTICIPANTATTRIBUTEID,
                    DisplayOrder = 1
                },
                new ParticipantAttributeDisplayOrderUpdateDTO()
                {
                    Id = PARTICIPANTATTRIBUTEID,
                    DisplayOrder = 2
                }
            };

            //Act.
            var response = await sut.UpdateParticipantDisplayOrderAsync(updateDto);

            // Assert.
            var paUpdate = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paUpdate
                .Should()
                .NotBeNull();

            paUpdate.Successful
                .Should()
                .BeTrue();

            paUpdate.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeleteParticipantAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);

            //Act.
            var response = await sut.DeleteParticipantAttributesAsync(PARTICIPANTATTRIBUTEID);

            // Assert.
            var paUpdate = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paUpdate
                .Should()
                .NotBeNull();

            paUpdate.Successful
                .Should()
                .BeTrue();

            paUpdate.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetParticipantAttributeByIdAsync_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeController(_participantAttributeService);
            _participantAttributeService.GetParticipantAttributeByIdAsync(Arg.Any<decimal>())
                .Returns(new ParticipantAttributeResult()
                {
                    Id = PARTICIPANTATTRIBUTEID,
                    Name = "PA_Test"
                });

            //Act.
            var response = await sut.GetParticipantAttributeByIdAsync(PARTICIPANTATTRIBUTEID);

            // Assert.
            var paUpdate = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            paUpdate.Successful
                .Should()
                .BeTrue();

            paUpdate.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task UpdateParticipantAttributeAsyncInt_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var updateDto = new ParticipantAttributeUpdateDto
            {
                Id = participantAttribute.Id,
                Name = participantAttribute.Name.ToUpper() + "_Test",
                IsTracked = true,
                SecurityMatrixEnabled = true,
                Disable = false
            };

            //Act.
            var response = await sut.UpdateParticipantAttributeAsync(updateDto);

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
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetParticipantAttributesById_Integration_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];

            //Act
            var response = await sut.GetParticipantAttributeByIdAsync(participantAttribute.Id);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task DeleteParticipantAttributes_Integration_Test()
        {
            //Arrange.
            var sut = GenerateParticipantAttributeController();
            var participantAttributes = await ParticipantAttributeService.GetParticipantAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];

            //Act
            var response = await sut.DeleteParticipantAttributesAsync(participantAttribute.Id);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetParticipantAttributeNamesAsync_Test()
        {
            // Arrange.
            var participantAttributes = new List<ParticipantAttributeNameResult>()
            {
                new ParticipantAttributeNameResult {Id = 1,Name = "xyz"},
                new ParticipantAttributeNameResult {Id = 2,Name = "abc"}
            };
            var sut = GenerateParticipantAttributeController(_participantAttributeService);
            _participantAttributeService.GetParticipantAttributeNamesAsync(Arg.Any<decimal>())
                .Returns(participantAttributes);

            //Act.
            var response = await sut.GetParticipantAttributeNamesAsync();

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var fetchedResults = JsonConvert.DeserializeObject<MetaData<List<ParticipantAttributeNameGetDto>>>(await response.Content.ReadAsStringAsync());
            fetchedResults.Should().NotBeNull();
            Assert.Equal(participantAttributes[0].Name, fetchedResults.Data[0].Name);
            Assert.Equal(participantAttributes[0].Id, fetchedResults.Data[0].Id);
        }

        public static IEnumerable<object[]> ParticipantAttributeData()
        {
            var randomNumber = new Random().Next(0, 150);
            var paName = $"PA_{randomNumber}";
            return Data(paName).Select(d => new object[] { d });

            IEnumerable<ParticipantAttributeCreateDto> Data(string name)
            {
                yield return new ParticipantAttributeCreateDto
                {
                    Name = name,
                    Description = default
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