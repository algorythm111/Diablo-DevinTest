using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.ParticipantAttribute;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.ParticipantAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class ParticipantAttributeMappingServiceTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company

        private readonly IEquityHolderAttributeMappingRepository _participantAttributeMappingRepo;
        private readonly int _userId;

        public ParticipantAttributeMappingServiceTest()
        {
            AutomapperFixture.Initialize();
            _participantAttributeMappingRepo = Substitute.For<IEquityHolderAttributeMappingRepository>();
            _userId = SessionScaffolder.GetUserId("ENGR");
        }

        [Fact]
        public async Task GetParticipantAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_participantAttributeMappingRepo);
            //Act
            var result = await sut.GetParticipantAttributeForAutocomplete(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllPaMappingForHistoryAsync_Test()
        {
            //Arrange
            const int attributeId = 1;
            const int equityHolderId = 1;

            var sut = CreateSubjectUnderTest(_participantAttributeMappingRepo);

            // Mock.
            _participantAttributeMappingRepo.GetAllPaMappingForHistoryAsync(Arg.Any<int>(), Arg.Any<decimal>(), Arg.Any<decimal>())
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

            //Act
            var result = await sut.GetAllPaMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

            //Assert
            result
                .Should()
                .NotBeNull();

            result.Count
                .Should()
                .Be(1);
        }

        [Fact]
        public async Task UpdatePaMappingHistoricalDataAsync_Test()
        {
            //Arrange
            var historyToUpdate = new ParticipantAttributeHistoryToUpdate();

            var sut = CreateSubjectUnderTest(_participantAttributeMappingRepo);

            // Mock.
            _participantAttributeMappingRepo.UpdatePaMappingHistoricalDataAsync(Arg.Any<int>(), Arg.Any<ParticipantAttributeHistoryToUpdate>(), Arg.Any<decimal>())
                .Returns(new SaveResult());

            //Act
            var result = await sut.UpdatePaMappingHistoricalDataAsync(COMPANY_ID, _userId, historyToUpdate);

            //Assert
            result
                .Should()
                .NotBeNull();

            result.Successful
                .Should()
                .BeTrue();
        }

        [Fact]
        public async Task DeletePaMappingHistoryAsync_Test()
        {
            //Arrange
            const int mappingId = 1;
            var historyIdsFromRoute = new List<ParticipantAttributeValueType>
            {
                new ParticipantAttributeValueType
                {
                    Id = 0,
                    ValueType = ParticipantAttributeValue.Current
                }
            };

            var sut = CreateSubjectUnderTest(_participantAttributeMappingRepo);

            // Mock.
            _participantAttributeMappingRepo.DeletePaMappingHistoryAsync(Arg.Any<decimal>(), Arg.Any<IList<ParticipantAttributeValueType>>(), Arg.Any<int>(), Arg.Any<decimal>())
                .Returns(new SaveResult());

            //Act
            var result = await sut.DeletePaMappingHistoryAsync(mappingId, historyIdsFromRoute, _userId, COMPANY_ID);

            //Assert
            result
                .Should()
                .NotBeNull();

            result.Successful
                .Should()
                .BeTrue();
        }

        private static EquityHolderAttributeMappingService CreateSubjectUnderTest(IEquityHolderAttributeMappingRepository participantAttributeMappingRepo = null)
        {
            return new EquityHolderAttributeMappingService(participantAttributeMappingRepo);
        }
    }
}
