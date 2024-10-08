using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Services;
using EM.DTO;
using EM.DTO.EquityHolderAttribute;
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
    public class EquityHolderAttributeControllerTest : BaseTest
    {
        private const string InvalidCreateParam = "Invalid request.";
        private const string NameAlreadyExists = "Participant Attribute name already exists.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private const int EQUITYHOLDERATTRIBUTEID = 1;

        private readonly IEquityHolderAttributeService _equityHolderAttributeService;

        public EquityHolderAttributeControllerTest()
        {
            AutomapperFixture.Initialize();
            _equityHolderAttributeService = Substitute.For<IEquityHolderAttributeService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(EquityHolderAttributeData))]
        public async Task CreateEquityHolderAttributeAsync_Test(EquityHolderAttributeCreateDTO createDto)
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();

            //Act.
            var response = await sut.CreateEquityHolderAttributeAsync(createDto);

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
        public async Task CreateEquityHolderAttributeAsync_NameExists_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new EquityHolderAttributeCreateDTO
            {
                Name = participantAttribute.Name,
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

            //Act.
            var response = await sut.CreateEquityHolderAttributeAsync(createDto);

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
        public async Task CreateEquityHolderAttributeAsync_NameExists_LowerCase_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new EquityHolderAttributeCreateDTO
            {
                Name = participantAttribute.Name.ToLower(),
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

            //Act.
            var response = await sut.CreateEquityHolderAttributeAsync(createDto);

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
        public async Task CreateEquityHolderAttributeAsync_NameExists_UpperCase_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var createDto = new EquityHolderAttributeCreateDTO
            {
                Name = participantAttribute.Name.ToUpper(),
                IsTracked = true,
                SecurityMatrixEnabled = false,
                Disable = false
            };

            //Act.
            var response = await sut.CreateEquityHolderAttributeAsync(createDto);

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
        public async Task GetEquityHolderAttributes_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();

            //Act
            var response = await sut.GetEquityHolderAttributesAsync();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<EquityHolderAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task CreateEquityHolderAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);

            //Act.
            var response = await sut.CreateEquityHolderAttributeAsync(default);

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
        public async Task UpdateEquityHolderAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);

            //Act.
            var response = await sut.UpdateEquityHolderAttributeAsync(default);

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
        public async Task UpdateEquityHolderAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);
            var updateDto = new EquityHolderAttributeUpdateDTO()
            {
                Id = EQUITYHOLDERATTRIBUTEID,
                Name = "PA_Test",
                IsTracked = false,
                Disable = false,
                SecurityMatrixEnabled = false
            };
            var paUpdateBo = new EquityHolderAttributeToUpdate()
            {
                Id = EQUITYHOLDERATTRIBUTEID,
                Name = "PA_Test",
                IsTracked = false,
                Disable = false,
                SecurityMatrixEnabled = false
            };

            //Act.
            var response = await sut.UpdateEquityHolderAttributeAsync(updateDto);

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
        public async Task UpdateEquityHolderDisplayOrderAsync_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);
            var updateDto = new List<EquityHolderAttributeDisplayOrderUpdateDTO>{
                new EquityHolderAttributeDisplayOrderUpdateDTO()
                {
                    Id = EQUITYHOLDERATTRIBUTEID,
                    DisplayOrder = 1
                },
                new EquityHolderAttributeDisplayOrderUpdateDTO()
                {
                    Id = EQUITYHOLDERATTRIBUTEID,
                    DisplayOrder = 2
                }
            };

            //Act.
            var response = await sut.UpdateEquityHolderDisplayOrderAsync(updateDto);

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
        public async Task DeleteEquityHolderAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);

            //Act.
            var response = await sut.DeleteEquityHolderAttributesAsync(EQUITYHOLDERATTRIBUTEID);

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
        public async Task GetEquityHolderAttributeByIdAsync_Test()
        {
            // Arrange.
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);
            _equityHolderAttributeService.GetEquityHolderAttributeByIdAsync(Arg.Any<decimal>(), Arg.Any<int>())
                .Returns(new EquityHolderAttributeResult()
                {
                    Id = EQUITYHOLDERATTRIBUTEID,
                    Name = "PA_Test"
                });

            //Act.
            var response = await sut.GetEquityHolderAttributeByIdAsync(EQUITYHOLDERATTRIBUTEID);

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
        public async Task UpdateEquityHolderAttributeAsyncInt_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];
            var updateDto = new EquityHolderAttributeUpdateDTO
            {
                Id = participantAttribute.Id,
                Name = participantAttribute.Name.ToUpper() + "_Test",
                IsTracked = true,
                SecurityMatrixEnabled = true,
                Disable = false
            };

            //Act.
            var response = await sut.UpdateEquityHolderAttributeAsync(updateDto);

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
        public async Task GetEquityHolderAttributesById_Integration_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];

            //Act
            var response = await sut.GetEquityHolderAttributeByIdAsync(participantAttribute.Id);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<EquityHolderAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task DeleteEquityHolderAttributes_Integration_Test()
        {
            //Arrange.
            var sut = GenerateEquityHolderAttributeController();
            var participantAttributes = await EquityHolderAttributeService.GetEquityHolderAttributesAsync(COMPANY_ID);
            var participantAttribute = participantAttributes[0];

            //Act
            var response = await sut.DeleteEquityHolderAttributesAsync(participantAttribute.Id);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<EquityHolderAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact]
        public async Task GetEquityHolderAttributeNamesAsync_Test()
        {
            // Arrange.
            var participantAttributes = new List<EquityHolderAttributeNameResult>()
            {
                new EquityHolderAttributeNameResult {Id = 1,Name = "xyz"},
                new EquityHolderAttributeNameResult {Id = 2,Name = "abc"}
            };
            var sut = GenerateEquityHolderAttributeController(_equityHolderAttributeService);
            _equityHolderAttributeService.GetParticipantAttributeNamesAsync(Arg.Any<decimal>())
                .Returns(participantAttributes);

            //Act.
            var response = await sut.GetParticipantAttributeNamesAsync();

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var fetchedResults = JsonConvert.DeserializeObject<MetaData<List<EquityHolderAttributeNameGetDto>>>(await response.Content.ReadAsStringAsync());
            fetchedResults.Should().NotBeNull();
            Assert.Equal(participantAttributes[0].Name, fetchedResults.Data[0].Name);
            Assert.Equal(participantAttributes[0].Id, fetchedResults.Data[0].Id);
        }
        public static IEnumerable<object[]> EquityHolderAttributeData()
        {
            var randomNumber = new Random().Next(0, 150);
            var paName = $"PA_{randomNumber}";
            return Data(paName).Select(d => new object[] { d });

            IEnumerable<EquityHolderAttributeCreateDTO> Data(string name)
            {
                yield return new EquityHolderAttributeCreateDTO
                {
                    Name = name,
                    Description = default
                };
            }
        }

        private EquityHolderAttributeController GenerateEquityHolderAttributeController(
            IEquityHolderAttributeService equityHolderAttributeService = null)
        {
            string sUId = string.Empty;
            if (equityHolderAttributeService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            }

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new EquityHolderAttributeController(equityHolderAttributeService ?? EquityHolderAttributeService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}