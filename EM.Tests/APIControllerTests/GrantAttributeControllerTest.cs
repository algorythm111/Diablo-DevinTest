using EM.BusinessLogic.Interfaces;
using EM.DTO;
using EM.DTO.GrantAttribute;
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
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class GrantAttributeControllerTest : BaseTest
    {
        private const string InvalidCreateParam = "Invalid request.";
        private const string NameAlreadyExists = "Grant Attribute name already exists.";
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA

        private readonly IGrantAttributeService _grantAttributeService;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public GrantAttributeControllerTest()
        {
            AutomapperFixture.Initialize();
            _grantAttributeService = Substitute.For<IGrantAttributeService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(GrantAttributeData))]
        public async Task CreateGrantAttributeAsync_Test(GrantAttributeCreateDto createDto)
        {
            //Arrange.
            var sut = GenerateGrantAttributeController();

            //Act.
            var response = await sut.CreateGrantAttributeAsync(createDto);
           
            // Assert.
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

            gaCreated.RecordsChanged
                .Should()
                .Be(1);

            gaCreated.CreatedIds.Count
                .Should()
                .Be(1);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateGrantAttributeAsync_NameExists_Test()
        {
            //Arrange.
            var sut = GenerateGrantAttributeController();
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID);
            var grantAttribute = grantAttributes[0];
            var createDto = new GrantAttributeCreateDto
            {
                Name = grantAttribute.Name,
                Disable = false
            };

            //Act.
            var response = await sut.CreateGrantAttributeAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var gaCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            gaCreated
                .Should()
                .NotBeNull();

            gaCreated.Successful
                .Should()
                .BeFalse();

            gaCreated.Errors.Count
                .Should()
                .Be(1);

            gaCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateGrantAttributeAsync_NameExists_LowerCase_Test()
        {
            //Arrange.
            var sut = GenerateGrantAttributeController();
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID);
            var grantAttribute = grantAttributes[0];
            var createDto = new GrantAttributeCreateDto
            {
                Name = grantAttribute.Name.ToLower(),
                Disable = false
            };

            //Act.
            var response = await sut.CreateGrantAttributeAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var gaCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            gaCreated
                .Should()
                .NotBeNull();

            gaCreated.Successful
                .Should()
                .BeFalse();

            gaCreated.Errors.Count
                .Should()
                .Be(1);

            gaCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateGrantAttributeAsync_NameExists_UpperCase_Test()
        {
            //Arrange.
            var sut = GenerateGrantAttributeController();
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID);
            var grantAttribute = grantAttributes[0];
            var createDto = new GrantAttributeCreateDto
            {
                Name = grantAttribute.Name.ToUpper(),
                Disable = false
            };

            //Act.
            var response = await sut.CreateGrantAttributeAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var gaCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            gaCreated
                .Should()
                .NotBeNull();

            gaCreated.Successful
                .Should()
                .BeFalse();

            gaCreated.Errors.Count
                .Should()
                .Be(1);

            gaCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetGrantAttributes_Test()
        {
            //Arrange.
            var sut = GenerateGrantAttributeController();

            //Act
            var response = await sut.GetGrantAttributesAsync();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<GrantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task CreateGrantAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);

            //Act.
            var response = await sut.CreateGrantAttributeAsync(default);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var gaCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            gaCreated
                .Should()
                .NotBeNull();

            gaCreated.Successful
                .Should()
                .BeFalse();

            gaCreated.Errors.Count
                .Should()
                .Be(1);

            gaCreated.Errors[0]
                .Should()
                .Be(InvalidCreateParam);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateGrantDisplayOrderAsync_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);
            var updateDto = new List<GrantAttributeDisplayOrderUpdateDTO>{
                new GrantAttributeDisplayOrderUpdateDTO()
                {
                    Id = 1,
                    DisplayOrder = 1
                },
                new GrantAttributeDisplayOrderUpdateDTO()
                {
                    Id = 2,
                    DisplayOrder = 2
                }
            };


            //Act.
            var response = await sut.UpdateGrantAttributeDisplayOrderAsync(updateDto, _tokenSource.Token);

            // Assert.
            var paUpdate = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            _tokenSource.Dispose();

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

        public static IEnumerable<object[]> GrantAttributeData()
        {
            var randomNumber = new Random().Next(0, 150);
            var gaName = $"GA_{randomNumber}";
            return Data(gaName).Select(d => new object[] { d });

            IEnumerable<GrantAttributeCreateDto> Data(string name)
            {
                yield return new GrantAttributeCreateDto
                {
                    Name = name,
                    Description = default,
                    Disable = false,
                    DataTypeId = 1,
                    ListOfValues = new List<GrantAttributeListValueDto>
                    {
                        new GrantAttributeListValueDto
                        {
                            Value = "India"
                        },
                        new GrantAttributeListValueDto
                        {
                            Value = "UK"
                        }
                    }
                };
            }
        }

        private GrantAttributeController GenerateGrantAttributeController(
            IGrantAttributeService grantAttributeService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new GrantAttributeController(grantAttributeService ?? GrantAttributeService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}
