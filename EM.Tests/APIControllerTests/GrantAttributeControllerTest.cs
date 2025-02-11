using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces;
using EM.DTO;
using EM.DTO.GrantAttribute;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities.Results;
using EM.Services.Controllers;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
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
            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );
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
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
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
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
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
            var grantAttributes = await GrantAttributeService.GetGrantAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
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
            var response = await sut.GetGrantAttributesAsync(_tokenSource.Token);
            _tokenSource.Dispose();
            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<GrantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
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

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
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

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateGrantAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);
            var updateDto = new GrantAttributeUpdateDto
            {
                Id = 1,
                Name = "Name",
                Description = "Description",
                Disable = false,
                ListValue = true,
                DataTypeId = GrantAttributeDataType.Date,
                ListOfValues = new List<GrantAttributeListValueDto> {
                    new GrantAttributeListValueDto
                    {
                          Id = 0,
                          Value = "Test"
                    },
                    new GrantAttributeListValueDto
                    {
                        Id=1,
                        Value ="TestEdited"
                    }
                },
                DeletedListOfValues = new List<GrantAttributeListValueDto>
                {
                    new GrantAttributeListValueDto
                    {
                        Id = 1,
                        Value ="Test"
                    }
                }
            };

            //Act.
            var response = await sut.UpdateGrantAttributeAsync(updateDto);

            // Assert.
            var updatedGrantAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedGrantAttribute
                .Should()
                .NotBeNull();

            updatedGrantAttribute.Successful
                .Should()
                .BeTrue();

            updatedGrantAttribute.Errors.Count
                .Should()
                .Be(0);
        }

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateGrantAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);

            //Act.
            var response = await sut.UpdateGrantAttributeAsync(default);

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

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeleteGrantAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);
            decimal id = 1;

            //Act.
            var response = await sut.DeleteGrantAttributesAsync(id);

            // Assert.
            var updatedGrantAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedGrantAttribute
                .Should()
                .NotBeNull();

            updatedGrantAttribute.Successful
                .Should()
                .BeTrue();

            updatedGrantAttribute.Errors.Count
                .Should()
                .Be(0);
        }

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeleteGrantAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateGrantAttributeController(_grantAttributeService);

            //Act.
            var response = await sut.DeleteGrantAttributesAsync(0);

            // Assert.
            var updatedGrantAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedGrantAttribute
                .Should()
                .NotBeNull();

            updatedGrantAttribute.Successful
                .Should()
                .BeTrue();

            updatedGrantAttribute.Errors.Count
                .Should()
                .Be(0);
        }

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetGrantAttributeById_Test()
        {
            //Arrange.           
            var sut = GenerateGrantAttributeController(_grantAttributeService);
            _grantAttributeService.GetGrantAttributeByIdAsync(default, COMPANY_ID)
                .Returns(new GrantAttributeResult());

            //Act
            var response = await sut.GetGrantAttributeByIdAsync(default);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<MetaData<List<GrantAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetEquityHolderAttributeValuesByIdAsync_Test()
        {
            //Arrange
            var sut = GenerateGrantAttributeController(_grantAttributeService);

            //Act
            var response = await sut.GetGrantAttributeValuesByIdAsync(default);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<IList<GrantAttributeValuesMappingGetDto>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
        }

        // TODO: This is temporary removed from UnitTest because of the dependency on the database. Re-enable it once the database dependency is removed.
        //[Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetGrantAttributeForAutocomplete_Test()
        {
            //Arrange.           
            var sut = GenerateGrantAttributeController(_grantAttributeService);
            _grantAttributeService.GetGrantAttributeForAutocomplete(COMPANY_ID)
                .Returns(new List<GrantAttributeAutoCompleteResult>());

            //Act
            var response = await sut.GetGrantAttributeForAutocomplete();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<MetaData<List<GrantAttributeAutocompleteDto>>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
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
                    DataTypeId = GrantAttributeDataType.Date,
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
