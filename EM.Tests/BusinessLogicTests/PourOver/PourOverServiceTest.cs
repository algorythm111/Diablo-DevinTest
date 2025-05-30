using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.PourOver;
using EM.BusinessLogic.Services.PourOver;
using EM.Entities.Results;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.BusinessLogicTests.PourOver
{
    [Trait("TestCategory", "UnitTest")]
    public class PourOverServiceTest : BaseTest
    {
        private const int COMPANY_ID = 111751; // ABCC Sample Company
        private const int _userId = 1;

        private readonly IPourOverRepository _pourOverRepository;
        public PourOverServiceTest()
        {
            AutomapperFixture.Initialize();
            _pourOverRepository = Substitute.For<IPourOverRepository>();
        }


        [Fact]
        public async Task GetPourOverActivityTypes_Test()
        {
            // Arrange
            var sut = CreateSubjectUnderTest(_pourOverRepository);

            // Act
            var result = await sut.GetPourOverActivityTypes();

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task GetPlanPourOver_Test()
        {
            // Arrange
            var sut = CreateSubjectUnderTest(_pourOverRepository);

            //Mock

            _pourOverRepository.GetPlanPourOver(COMPANY_ID, 123)
                .Returns(new List<PourOverResult>
                {
                    new PourOverResult
                    {
                        Id = 1,
                        ActivityType = "Test Activity",
                        SourcePlanName = "Source Plan",
                        TargetPlanName = "Target Plan",
                        SourcePlanId = 1,
                        TargetPlanId = 2,
                        ActivityTypeId = 1,
                        EffectiveDate = DateTime.UtcNow,
                        PourOverTreatment = "Y"
                    },
                     new PourOverResult
                    {
                        Id = 1,
                        ActivityType = "Test Activity2",
                        SourcePlanName = "Source Plan2",
                        TargetPlanName = "Target Plan2",
                        SourcePlanId = 3,
                        TargetPlanId = 4,
                        ActivityTypeId = 5,
                        EffectiveDate = DateTime.UtcNow,
                        PourOverTreatment = "Y"
                    }
                });

            // Act
            var result = await sut.GetPlanPourOver(COMPANY_ID, 123);

            // Assert
            Assert.NotNull(result);
        }

        [Fact]
        public async Task CreatePlanPourOver_Test()
        {
            // Arrange
            var sut = CreateSubjectUnderTest(_pourOverRepository);
            var pourOverRequest = new PourOverToCreate
            {
                SourcePlanId = 1,
                TargetPlanId = 2,
                ActivityTypeId = 1,
                EffectiveDate = DateTime.UtcNow
            };
            _pourOverRepository.CreatePlanPourOver(pourOverRequest, COMPANY_ID, 123)
                 .Returns(new SaveResult());
            pourOverRequest.Id = 1;
            // Act
            var result = await sut.CreatePlanPourOver(pourOverRequest, COMPANY_ID, 123);

            // Assert.
            result.Successful
                .Should()
                .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }

        private static PourOverService CreateSubjectUnderTest(IPourOverRepository pourOverRepository = null)
        {
            return new PourOverService(pourOverRepository);
        }

    }
}
