using EM.BusinessLogic.Enums;
using EM.BusinessLogic.EquityHolderAttribute;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Services;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.EquityHolderAttribute
{
    [Trait("TestCategory", "UnitTest")]
    public class EquityHolderAttributeMappingServiceTest : BaseTest
    {
        private const int COMPANY_ID = 106371; // ABCC Sample Company
        private const int USER_ID = 1;

        private readonly IEquityHolderAttributeMappingRepository _equityHolderAttributeMappingRepo;

        public EquityHolderAttributeMappingServiceTest()
        {
            AutomapperFixture.Initialize();
            _equityHolderAttributeMappingRepo = Substitute.For<IEquityHolderAttributeMappingRepository>();
        }

        [Fact]
        public async Task GetEquityHolderAttributeForAutocomplete_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_equityHolderAttributeMappingRepo);
            //Act
            var result = await sut.GetEquityHolderAttributeForAutocomplete(COMPANY_ID);
            //Assert
            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetAllEquityHolderAttributeMappingForHistoryAsync_Test()
        {
            //Arrange
            const int attributeId = 1;
            const int equityHolderId = 1;

            var sut = CreateSubjectUnderTest(_equityHolderAttributeMappingRepo);

            // Mock.
            _equityHolderAttributeMappingRepo.GetAllEquityHolderAttributeMappingForHistoryAsync(Arg.Any<int>(), Arg.Any<decimal>(), Arg.Any<decimal>())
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

            //Act
            var result = await sut.GetAllEquityHolderAttributeMappingForHistoryAsync(COMPANY_ID, equityHolderId, attributeId);

            //Assert
            result
                .Should()
                .NotBeNull();

            result.Count
                .Should()
                .Be(1);
        }

        [Fact]
        public async Task UpdateEquityHolderAttributeMappingHistoricalDataAsync_Test()
        {
            //Arrange
            var historyToUpdate = new EquityHolderAttributeHistoryToUpdate();

            var sut = CreateSubjectUnderTest(_equityHolderAttributeMappingRepo);

            // Mock.
            _equityHolderAttributeMappingRepo.UpdateEquityHolderAttributeMappingHistoricalDataAsync(Arg.Any<int>(), Arg.Any<EquityHolderAttributeHistoryToUpdate>(), Arg.Any<decimal>())
                .Returns(new SaveResult());

            //Act
            var result = await sut.UpdateEquityHolderAttributeMappingHistoricalDataAsync(COMPANY_ID, USER_ID, historyToUpdate);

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
            var historyIdsFromRoute = new List<EquityHolderAttributeValueType>
            {
                new EquityHolderAttributeValueType
                {
                    Id = 0,
                    ValueType = EquityHolderAttributeValue.Current
                }
            };

            var sut = CreateSubjectUnderTest(_equityHolderAttributeMappingRepo);

            // Mock.
            _equityHolderAttributeMappingRepo.DeleteEquityHolderAttributeMappingHistoryAsync(Arg.Any<decimal>(), Arg.Any<IList<EquityHolderAttributeValueType>>(), Arg.Any<int>(), Arg.Any<decimal>())
                .Returns(new SaveResult());

            //Act
            var result = await sut.DeleteEquityHolderAttributeMappingHistoryAsync(mappingId, historyIdsFromRoute, USER_ID, COMPANY_ID);

            //Assert
            result
                .Should()
                .NotBeNull();

            result.Successful
                .Should()
                .BeTrue();
        }

        private static EquityHolderAttributeMappingService CreateSubjectUnderTest(IEquityHolderAttributeMappingRepository participantAttributeMappingRepo = null, IAccountingRepository accountingRepository = null, IEquityHolderRepository equityHolderRepository = null)
        {
            return new EquityHolderAttributeMappingService(participantAttributeMappingRepo, accountingRepository, equityHolderRepository);
        }
    }
}
