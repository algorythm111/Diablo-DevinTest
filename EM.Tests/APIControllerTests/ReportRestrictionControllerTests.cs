using EM.BusinessLogic.Interfaces.Services;
using EM.Tests.Fixtures;
using Newtonsoft.Json;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Xunit;
using EM.DTO.ReportRestriction;
using EM.Services.Controllers;
using EM.Tests.Helpers;
using FluentAssertions;
using EM.Entities.Results;
using EM.DTO;

namespace EM.Tests.APIControllerTests
{
    public class ReportRestrictionControllerTests : BaseTest
    {
        private readonly IReportRestrictionService _reportRestrictionService;
        private const int COMPANY_ID = 111751; // AAA Demo Company
        private const int ROLE_ID = 1000; // Security Admin - Restrictions

        private const string NameAlreadyExists = "Report Restriction Name already exists.";
        private const string InvalidCreateParam = "Invalid request.";

        public ReportRestrictionControllerTests()
        {
            AutomapperFixture.Initialize();
            _reportRestrictionService = Substitute.For<IReportRestrictionService>();
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Theory(Skip = "Used for testing api only.")]
        [MemberData(nameof(ReportRestrictionData))]
        public async Task CreateReportRestrictionAsync_Test(ReportRestrictonEntitiesDTO createDto)
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();

            //Act.
            var response = await sut.CreateReportRestrictionAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var restrictionCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            restrictionCreated
                .Should()
                .NotBeNull();

            restrictionCreated.Successful
                .Should()
                .BeTrue();

            restrictionCreated.Errors.Count
                .Should()
                .Be(0);

            restrictionCreated.RecordsChanged
                .Should()
                .Be(1);

            restrictionCreated.CreatedIds.Count
                .Should()
                .Be(1);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateReportRestrictionAsync_NameExists_LowerCase_Test()
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();
            var restrictions = await ReportRestrictionService.GetReportRestrictionsAsync(COMPANY_ID);
            var restriction = restrictions[0];
            var createDto = new ReportRestrictonEntitiesDTO
            {
                RestrictionName = restriction.RestrictionName.ToLower(),
                IsDeleted = "N"
            };

            //Act.
            var response = await sut.CreateReportRestrictionAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var restrictionCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            restrictionCreated
                .Should()
                .NotBeNull();

            restrictionCreated.Successful
                .Should()
                .BeFalse();

            restrictionCreated.Errors.Count
                .Should()
                .Be(1);

            restrictionCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }
        
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateReportRestrictionAsync_NameExists_UpperCase_Test()
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();
            var restrictions = await ReportRestrictionService.GetReportRestrictionsAsync(COMPANY_ID);
            var restriction = restrictions[0];
            var createDto = new ReportRestrictonEntitiesDTO
            {
                RestrictionName = restriction.RestrictionName.ToUpper(),
                IsDeleted = "N"
            };

            //Act.
            var response = await sut.CreateReportRestrictionAsync(createDto);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var restrictionCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            restrictionCreated
                .Should()
                .NotBeNull();

            restrictionCreated.Successful
                .Should()
                .BeFalse();

            restrictionCreated.Errors.Count
                .Should()
                .Be(1);

            restrictionCreated.Errors[0]
                .Should()
                .Be(NameAlreadyExists);
        }
        [Trait("TestCategory", "UnitTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task CreateReportRestrictionAsync_InvalidTest()
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();

            //Act.
            var response = await sut.CreateReportRestrictionAsync(default);

            // Assert.
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var restrictionCreated = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            restrictionCreated
                .Should()
                .NotBeNull();

            restrictionCreated.Successful
                .Should()
                .BeFalse();

            restrictionCreated.Errors.Count
                .Should()
                .Be(1);

            restrictionCreated.Errors[0]
                .Should()
                .Be(InvalidCreateParam);
        }

        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetReportRestrictions_Test()
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();

            //Act
            var response = await sut.GetReportRestrictionsAsync();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedRestrictions = JsonConvert.DeserializeObject<MetaData<IList<ReportRestrictonEntitiesDTO>>>(await response.Content.ReadAsStringAsync());

            fetchedRestrictions.Should().NotBeNull();
        }
        
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetReportRestrictionCategories_Test()
        {
            //Arrange.
            var sut = GenerateReportRestrictionController();
            var restrictions = await ReportRestrictionService.GetReportRestrictionsAsync(COMPANY_ID);
            var restrictionId = restrictions[0].RestrictionId;

            //Act
            var response = await sut.GetReportRestrictionsCategoriesAsync(restrictionId);

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedCategories = JsonConvert.DeserializeObject<MetaData<IList<ReportRestrictionCategoryDTO>>>(await response.Content.ReadAsStringAsync());

            fetchedCategories.Should().NotBeNull();
        }

        public static IEnumerable<object[]> ReportRestrictionData()
        {
            var randomNumber = new Random().Next(0, 150);
            var paName = "Restriction_Test";
            return Data(paName).Select(d => new object[] { d });

            IEnumerable<ReportRestrictonEntitiesDTO> Data(string name)
            {
                yield return new ReportRestrictonEntitiesDTO
                {
                    RestrictionName = name,
                    IsDeleted = "N"
                };
            }
        }
        private ReportRestrictionController GenerateReportRestrictionController(
            IReportRestrictionService reportRestrictionService = null)
        {
            var sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
            SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new ReportRestrictionController(reportRestrictionService ?? ReportRestrictionService)
                {
                    ControllerContext = context
                };

            return controller;
        }

    }
}
