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
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class ParticipantAttributeMappingControllerTest : BaseTest
    {
        private const string INVALID_REQUEST = "Invalid Request.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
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
                new ParticipantAttributeParticipantMappingResult {ParticipantAttributeValue = "xyz"},
                new ParticipantAttributeParticipantMappingResult {ParticipantAttributeValue = "abc"}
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
            Assert.Equal(participantAttributeValues[0].ParticipantAttributeValue, fetchedResults[0].ParticipantAttributeValue);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetParticipantAttributeForAutocomplete_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);
            _participantAttributeMappingService.GetParticipantAttributeForAutocomplete(Arg.Any<int>())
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

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetAllPaMappingForHistoryAsync_Test()
        {
            // Arrange.
            const int attributeId = 1;
            const int equityHolderId = 1;

            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);

            // Mock.
            _participantAttributeMappingService.GetAllPaMappingForHistoryAsync(Arg.Any<int>(), Arg.Any<decimal>(), Arg.Any<decimal>())
                            .Returns(new List<ParticipantAttributeHistoryResult>
                            {
                                new ParticipantAttributeHistoryResult
                                {
                                    Id = attributeId,
                                    MappingId = 2,
                                    AsOfDate = DateTime.Now,
                                    Value = "MockData"
                                }
                            });

            //Act.
            var response = await sut.GetAllPaMappingForHistoryAsync(equityHolderId, attributeId);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var results = JsonConvert.DeserializeObject<MetaData<IList<ParticipantAttributeHistoryDto>>>(await response.Content.ReadAsStringAsync());

            results
                .Should()
                .NotBeNull();

            results.Data.Count
                .Should()
                .Be(1);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdatePaMappingHistoricalDataAsync_InvalidRequest_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);

            //Act.
            var response = await sut.UpdatePaMappingHistoricalDataAsync(null);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.BadRequest);

            var results = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            results
                .Should()
                .NotBeNull();

            results.Successful
                .Should()
                .BeFalse();

            results.Errors.Count
                .Should()
                .Be(1);

            results.Errors[0]
                .Should()
                .Be(INVALID_REQUEST);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task UpdatePaMappingHistoricalDataAsync_Test()
        {
            // Arrange.
            var historyUpdateDto = new ParticipantAttributeHistoryUpdateDto
            {
                Histories = new List<ParticipantAttributeHistoryUpdateDto.History>
                {
                    new  ParticipantAttributeHistoryUpdateDto.History
                    {
                        Id = 1,
                        MappingId = 2,
                        Value = "MockData",
                        ValueType = 1
                    }
                }
            };
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);

            // Mock.
            _participantAttributeMappingService.UpdatePaMappingHistoricalDataAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<ParticipantAttributeHistoryToUpdate>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.UpdatePaMappingHistoricalDataAsync(historyUpdateDto);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var results = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            results
                .Should()
                .NotBeNull();

            results.Successful
                .Should()
                .BeTrue();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task DeletePaMappingHistoryAsync_Test()
        {
            // Arrange.
            const int mappingId = 1;
            var sut = GenerateParticipantAttributeMappingController(_participantAttributeMappingService);

            // Mock.
            _participantAttributeMappingService.DeletePaMappingHistoryAsync(Arg.Any<decimal>(), Arg.Any<IList<ParticipantAttributeValueType>>(), Arg.Any<int>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.DeletePaMappingHistoryAsync(mappingId);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var results = JsonConvert.DeserializeObject<SaveResult>(await response.Content.ReadAsStringAsync());

            results
                .Should()
                .NotBeNull();

            results.Successful
                .Should()
                .BeTrue();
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
