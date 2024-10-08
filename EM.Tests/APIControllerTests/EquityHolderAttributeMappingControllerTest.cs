using EM.BusinessLogic.Enums;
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
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class EquityHolderAttributeMappingControllerTest : BaseTest
    {
        private const string INVALID_REQUEST = "Invalid Request.";

        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int ROLE_ID = 22; // SOA
        private readonly IEquityHolderAttributeMappingService _equityHolderAttributeMappingService;
        public EquityHolderAttributeMappingControllerTest()
        {
            AutomapperFixture.Initialize();
            _equityHolderAttributeMappingService = Substitute.For<IEquityHolderAttributeMappingService>();
        }


        [Trait("TestCategory", "IntegrationTest")]
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public async Task GetParticipantAttributeValuesByIdAsync_Test(decimal id)
        {
            // Arrange.
            var participantAttributeValues = new List<EquityHolderAttributeEquityHolderMappingResult>()
                        {
                new EquityHolderAttributeEquityHolderMappingResult {EquityHolderAttributeValue = "xyz"},
                new EquityHolderAttributeEquityHolderMappingResult {EquityHolderAttributeValue = "abc"}
            };
            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);
            _equityHolderAttributeMappingService.GetEquityHolderAttributeValuesByIdAsync(Arg.Any<decimal>(), Arg.Any<decimal>())
                .Returns(participantAttributeValues);

            //Act.
            var response = await sut.GetEquityHolderAttributeValuesByIdAsync(id);

            // Assert.
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);
            var fetchedResults = JsonConvert.DeserializeObject<List<EquityHolderAttributeParticipantMappingGetDto>>(await response.Content.ReadAsStringAsync());
            fetchedResults.Should().NotBeNull();
            Assert.Equal(participantAttributeValues[0].EquityHolderAttributeValue, fetchedResults[0].EquityHolderAttributeValue);
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetEquityHolderAttributeForAutocomplete_Test()
        {
            // Arrange.
            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);
            _equityHolderAttributeMappingService.GetEquityHolderAttributeForAutocomplete(Arg.Any<int>())
                .Returns(new List<EquityHolderAttributeAutoCompleteResult>()
                {
                    new EquityHolderAttributeAutoCompleteResult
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
            var response = await sut.GetEquityHolderAttributeForAutocomplete();

            //Assert
            response.Should().BeAssignableTo<HttpResponseMessage>();
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var fetchedPa = JsonConvert.DeserializeObject<MetaData<List<EquityHolderAttributeAutocompleteDto>>>(await response.Content.ReadAsStringAsync());

            fetchedPa.Should().NotBeNull();
        }

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetAllPaMappingForHistoryAsync_Test()
        {
            // Arrange.
            const int attributeId = 1;
            const int equityHolderId = 1;

            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);

            // Mock.
            _equityHolderAttributeMappingService.GetAllEquityHolderAttributeMappingForHistoryAsync(Arg.Any<int>(), Arg.Any<decimal>(), Arg.Any<decimal>())
                            .Returns(new List<EquityHolderAttributeHistoryResult>
                            {
                                new EquityHolderAttributeHistoryResult
                                {
                                    Id = attributeId,
                                    MappingId = 2,
                                    AsOfDate = DateTime.Now,
                                    Value = "MockData"
                                }
                            });

            //Act.
            var response = await sut.GetAllEquityHolderAttributeMappingForHistoryAsync(equityHolderId, attributeId);

            //Assert
            response
                .Should()
                .BeAssignableTo<HttpResponseMessage>();

            response.StatusCode
                .Should()
                .Be(HttpStatusCode.OK);

            var results = JsonConvert.DeserializeObject<MetaData<IList<EquityHolderAttributeHistoryDto>>>(await response.Content.ReadAsStringAsync());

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
            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);

            //Act.
            var response = await sut.UpdateEquityHolderAttributeMappingHistoricalDataAsync(null);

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
            var historyUpdateDto = new EquityHolderAttributeHistoryUpdateDto
            {
                Histories = new List<EquityHolderAttributeHistoryValueUpdateDto>
                {
                    new  EquityHolderAttributeHistoryValueUpdateDto
                    {
                        Id = 1,
                        MappingId = 2,
                        Value = "MockData",
                        ValueType = 1
                    }
                }
            };
            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);

            // Mock.
            _equityHolderAttributeMappingService.UpdateEquityHolderAttributeMappingHistoricalDataAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<EquityHolderAttributeHistoryToUpdate>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.UpdateEquityHolderAttributeMappingHistoricalDataAsync(historyUpdateDto);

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
            var historyIds = new List<EquityHolderAttributeValueType>
            {
                new EquityHolderAttributeValueType
                {
                    Id = 0,
                    ValueType = EquityHolderAttributeValue.Current
                },
                new EquityHolderAttributeValueType
                {
                    Id = 1,
                    ValueType = EquityHolderAttributeValue.Historical
                },
                new EquityHolderAttributeValueType
                {
                    Id = 2,
                    ValueType = EquityHolderAttributeValue.Future
                }
            };
            var sut = GenerateParticipantAttributeMappingController(_equityHolderAttributeMappingService);

            // Mock.
            _equityHolderAttributeMappingService.DeleteEquityHolderAttributeMappingHistoryAsync(Arg.Any<decimal>(), Arg.Any<IList<EquityHolderAttributeValueType>>(), Arg.Any<int>(), Arg.Any<int>())
                .Returns(new SaveResult());

            //Act.
            var response = await sut.DeleteEquityHolderAttributeMappingHistoryAsync(mappingId, historyIds);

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

        private EquityHolderAttributeMappingController GenerateParticipantAttributeMappingController(
           IEquityHolderAttributeMappingService equityHolderAttributeMappingService = null)
        {
            string sUId = string.Empty;
            if (equityHolderAttributeMappingService == null)
            {
                sUId = SessionScaffolder.DirectSessionGeneration(DefaultUser);
                SessionScaffolder.Setup(sUId, ROLE_ID, COMPANY_ID);
            }
            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new EquityHolderAttributeMappingController(equityHolderAttributeMappingService ?? EquityHolderAttributeMappingService)
                {
                    ControllerContext = context
                };

            return controller;
        }
    }
}
