using EM.BusinessLogic.GrantAttribute;
using EM.BusinessLogic.Interfaces.PourOver;
using EM.BusinessLogic.PourOver;
using EM.DTO.GrantAttribute.Enums;
using EM.Entities;
using EM.Entities.GrantAttribute;
using EM.Entities.Plans;
using EM.Entities.PourOver;
using EM.Entities.Repositories;
using FluentAssertions;
using Moq;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class PourOverRepositoryTest : BaseTest
    {
        private const int COMPANY_ID = 106371;
        private const int USER_ID = 1;

        private readonly IOracleContext _dbContextMock;

        public PourOverRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }

        [Fact]
        public async Task GetPourOverActivityType_Test()
        {
            _dbContextMock.WithMockData(x => x.EMS_PLAN_POUR_OVER_ACTIVITY_TYPE, new List<EMS_PLAN_POUR_OVER_ACTIVITY_TYPE>
            {
                new EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                {
                    Id = 1,
                    ActivityTypeName = "Test Activity Type"
                },
                new EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                {
                    Id = 2,
                    ActivityTypeName = "Test Activity 2"
                },
                new EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                {
                    Id = 3,
                    ActivityTypeName = "Test Activity 3"
                }
            });

            var sut = CreateSubjectUnderTest(_dbContextMock);
            var result = await sut.GetPourOverActivityTypes();

            //Assert.
            result.Should().NotBeNull();
            result.Should().HaveCountGreaterThan(0);
            result.Should().ContainSingle(x => x.ActivityName == "Test Activity Type");
        }

        [Fact]
        public async Task GetPourOver_Test()
        {
            // Arrange
            var pourOvers = new List<EMS_PLAN_POUR_OVER>
            {
                new EMS_PLAN_POUR_OVER
                {
                    Id = 1,
                    EffectiveDate = DateTime.UtcNow,
                    ActivityTypeId = 1,
                    SourcePlanId = 123,
                    TargetPlanId = 2,
                    PourOverTreatment = "Y",
                    CompanyId = COMPANY_ID,
                    TriggerSource = "USER",
                    EMS_PLAN_POUR_OVER_ACTIVITY_TYPE = new EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                    {
                        Id = 1,
                        ActivityTypeName = "Test Activity Type"
                    },
                    BS__EMS_STOCK_OPTION_PLAN_SOURCE = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 123,
                        STOCKOPTIONPLANNAME = "Source Plan"
                    },
                    BS__EMS_STOCK_OPTION_PLAN_TARGET = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 2,
                        STOCKOPTIONPLANNAME = "Target Plan"
                    }
                },
                new EMS_PLAN_POUR_OVER
                {
                    Id = 2,
                    EffectiveDate = DateTime.UtcNow,
                    ActivityTypeId = 2,
                    SourcePlanId = 123,
                    TargetPlanId = 3,
                    PourOverTreatment = "N",
                    TriggerSource = "USER",
                    EMS_PLAN_POUR_OVER_ACTIVITY_TYPE = new EMS_PLAN_POUR_OVER_ACTIVITY_TYPE
                    {
                        Id = 1,
                        ActivityTypeName = "Test Activity Type"
                    },
                    BS__EMS_STOCK_OPTION_PLAN_SOURCE = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 123,
                        STOCKOPTIONPLANNAME = "Source Plan"
                    },
                    BS__EMS_STOCK_OPTION_PLAN_TARGET = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 2,
                        STOCKOPTIONPLANNAME = "Target Plan"
                    }
                }
            };

            _dbContextMock.WithMockData(x => x.EMS_PLAN_POUR_OVER, pourOvers);

            var sut = CreateSubjectUnderTest(_dbContextMock);

            // Act
            var result = await sut.GetPlanPourOver(COMPANY_ID, 123);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(1);
            result.Should().ContainSingle(x => x.Id == 1);
        }

        [Fact]
        public async Task IsPlanExpired_Return_True_Test()
        {
            // Arrange
            var stockPlan = new BS__EMS_STOCK_OPTION_PLAN
            {
                STOCKOPTIONPLANID = 123m,
                EFFECTIVEDATE = DateTime.UtcNow.AddYears(-5),
                EXPIRATIONYEARS = 2
            };

            _dbContextMock.WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, stockPlan);

            var sut = CreateSubjectUnderTest(_dbContextMock);

            // Act
            var result = await sut.isPlanExpired(123m);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public async Task IsPlanExpired_Return_False_Test()
        {
            // Arrange
            var stockPlan = new BS__EMS_STOCK_OPTION_PLAN
            {
                STOCKOPTIONPLANID = 123m,
                EFFECTIVEDATE = DateTime.UtcNow.AddYears(-5),
                EXPIRATIONYEARS = 7
            };

            _dbContextMock.WithMockData(x => x.BS__EMS_STOCK_OPTION_PLANS, stockPlan);

            var sut = CreateSubjectUnderTest(_dbContextMock);

            // Act
            var result = await sut.isPlanExpired(123m);

            // Assert
            result.Should().BeFalse();
        }

        private static PourOverRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new PourOverRepository(oracleContext);
        }
        
    }
}
