using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.TransactionAttribute;
using EM.DTO;
using EM.DTO.TransactionAttribute;
using EM.DTO.TransactionAttribute.Enums;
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
    public class TransactionAttributeControllerTest : BaseTest
    {
        private const string InvalidCreateParam = "Invalid request.";
        private const string NameAlreadyExists = "Transaction Attribute name already exists.";
        private const long COMPANY_ID = 106371; // ABCC Sample Company
        private const long ROLE_ID = 22; // SOA
        private const int TRANSACTIONATTRIBUTEID = 1;

        private readonly ITransactionAttributeService _transactionAttributeService;
        private readonly CancellationTokenSource _tokenSource = new CancellationTokenSource();

        public TransactionAttributeControllerTest()
        {
            HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://tempuri.org", ""),
            new HttpResponse(new StringWriter())
            );
            AutomapperFixture.Initialize();
            _transactionAttributeService = Substitute.For<ITransactionAttributeService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(TransactionAttributeData))]
        public async Task CreateTransactionAttributeAsync_Test(TransactionAttributeCreateDto createDto)
        {
            //Arrange.
            var sut = GenerateTransactionAttributeController();

            //Act.
            var response = await sut.CreateTransactionAttributeAsync(createDto);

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
        public async Task CreateTransactionAttributeAsync_NameExists_Test()
        {
            //Arrange.
            var sut = GenerateTransactionAttributeController();
            var transactionAttributes = await TransactionAttributeService.GetTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
            var transactionAttribute = transactionAttributes[0];
            var createDto = new TransactionAttributeCreateDto
            {
                Name = transactionAttribute.Name,
                Disable = false
            };

            //Act.
            var response = await sut.CreateTransactionAttributeAsync(createDto);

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
        public async Task CreateTransactionAttributeAsync_NameExists_LowerCase_Test()
        {
            //Arrange.
            var sut = GenerateTransactionAttributeController();
            var transactionAttributes = await TransactionAttributeService.GetTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
            var transactionAttribute = transactionAttributes[0];
            var createDto = new TransactionAttributeCreateDto
            {
                Name = transactionAttribute.Name.ToLower(),
                Disable = false
            };

            //Act.
            var response = await sut.CreateTransactionAttributeAsync(createDto);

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
        public async Task CreateTransactionAttributeAsync_NameExists_UpperCase_Test()
        {
            //Arrange.
            var sut = GenerateTransactionAttributeController();
            var transactionAttributes = await TransactionAttributeService.GetTransactionAttributesAsync(COMPANY_ID, _tokenSource.Token);
            _tokenSource.Dispose();
            var transactionAttribute = transactionAttributes[0];
            var createDto = new TransactionAttributeCreateDto
            {
                Name = transactionAttribute.Name.ToUpper(),
                Disable = false
            };

            //Act.
            var response = await sut.CreateTransactionAttributeAsync(createDto);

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
        public async Task GetTransactionAttributes_Test()
        {
            //Arrange.
            var sut = GenerateTransactionAttributeController();

            //Act
            var response = await sut.GetTransactionAttributesAsync(_tokenSource.Token);
            _tokenSource.Dispose();
            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<TransactionAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task CreateTransactionAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);

            //Act.
            var response = await sut.CreateTransactionAttributeAsync(default);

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
        public async Task UpdateTransactionDisplayOrderAsync_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);
            var updateDto = new List<TransactionAttributeDisplayOrderUpdateDTO>{
                new TransactionAttributeDisplayOrderUpdateDTO()
                {
                    Id = 1,
                    DisplayOrder = 1
                },
                new TransactionAttributeDisplayOrderUpdateDTO()
                {
                    Id = 2,
                    DisplayOrder = 2
                }
            };


            //Act.
            var response = await sut.UpdateTransactionAttributeDisplayOrderAsync(updateDto, _tokenSource.Token);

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

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetTransactionAttributeById_Test()
        {
            //Arrange.           
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);
            _transactionAttributeService.GetTransactionAttributeByIdAsync(Arg.Any<long>(), Arg.Any<long>())
                .Returns(new TransactionAttributeResult()
                {
                    Id = TRANSACTIONATTRIBUTEID,
                });

            //Act
            var response = await sut.GetTransactionAttributeByIdAsync(TRANSACTIONATTRIBUTEID);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var result = JsonConvert.DeserializeObject<MetaData<List<TransactionAttributeGetDto>>>(await response.Content.ReadAsStringAsync());

            result.Should().NotBeNull();
        }

        public static IEnumerable<object[]> TransactionAttributeData()
        {
            var randomNumber = new Random().Next(0, 15);
            var gaName = $"TA_{randomNumber}";
            return Data(gaName).Select(d => new object[] { d });

            IEnumerable<TransactionAttributeCreateDto> Data(string name)
            {
                yield return new TransactionAttributeCreateDto
                {
                    Name = name,
                    Description = default,
                    Disable = false,
                    DataTypeId = TransactionAttributeDataType.Date
                };
            }
        }

        private TransactionAttributeController GenerateTransactionAttributeController(
            ITransactionAttributeService transactionAttributeService = null)
        {
            string sUId = string.Empty;
            if (transactionAttributeService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, (int)ROLE_ID, (int)COMPANY_ID);
            }
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new TransactionAttributeController(transactionAttributeService ?? TransactionAttributeService)
                {
                    ControllerContext = context
                };

            return controller;
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateTransactionAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);
            var updateDto = new TransactionAttributeUpdateDto
            {
                Id = 1,
                Name = "Name",
                Description = "Description",
                Disable = false,               
                DataTypeId = TransactionAttributeDataType.Date            
             
            };

            //Act.
            var response = await sut.UpdateTransactionAttributeAsync(updateDto);

            // Assert.
            var updatedTransactionAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedTransactionAttribute
                .Should()
                .NotBeNull();

            updatedTransactionAttribute.Successful
                .Should()
                .BeTrue();

            updatedTransactionAttribute.Errors.Count
                .Should()
                .Be(0);
        }
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdateTransactionAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);

            //Act.
            var response = await sut.UpdateTransactionAttributeAsync(default);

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
        public async Task DeleteTransactionAttributeAsync_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);
            decimal id = 1;

            //Act.
            var response = await sut.DeleteTransactionAttributesAsync(id);

            // Assert.
            var updatedTransactionAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedTransactionAttribute
                .Should()
                .NotBeNull();

            updatedTransactionAttribute.Successful
                .Should()
                .BeTrue();

            updatedTransactionAttribute.Errors.Count
                .Should()
                .Be(0);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeleteTransactionAttributeAsync_Invalid_Test()
        {
            // Arrange.
            var sut = GenerateTransactionAttributeController(_transactionAttributeService);

            //Act.
            var response = await sut.DeleteTransactionAttributesAsync(0);

            // Assert.
            var updatedTRansactionAttribute = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            updatedTRansactionAttribute
                .Should()
                .NotBeNull();

            updatedTRansactionAttribute.Successful
                .Should()
                .BeTrue();

            updatedTRansactionAttribute.Errors.Count
                .Should()
                .Be(0);
        }
    }
}
