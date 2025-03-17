using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using NSubstitute;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using EM.Entities.Helpers;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features;
using EM.Entities.Accounting;
using EM.Entities.Enums;
using EM.Entities.Lookups;
using Moq;
using System.Data.Entity;
using EM.Entities.Functions;
using LinqKit;
using EM.Entities.Companies;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantRepositoryTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly IFeatureRepository _featureRepository;
        private const int COMPANY_ID = 111751; // AAA Demo Company
        private readonly IOracleFunctions _oracleFunctions;

        public GrantRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _fieldLevelRestrictionFilterRepository = Substitute.For<IFieldLevelRestrictionFilterRepository>();
            _featureRepository = Substitute.For<IFeatureRepository>();
            _oracleFunctions = Substitute.For<IOracleFunctions>();
            _oracleFunctions.F_WRAP_GET_FORFEITUREMETHOD.Returns((x1, x2, x3, x4, x5, x6, x7) => x7.ToString());
        }

        [Fact]
        public async Task GetGrantInfo_Test()
        {
            // Mock Option Grant Data
            _dbContextMock.WithMockData(x => x.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT
            {
                BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                {
                    STOCKOPTIONPLANID = 1,
                    EXPENSEALLOCATIONMETHOD = "S"
                },
                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                {
                    EQUITYHOLDERID = 1,
                    FIRSTNAME = "John",
                    LASTNAME = "Doe",
                    OWNERNAME = "owner",
                    MIDDLENAME = "middle",
                    EQUITYHOLDERCODE = "code"
                },
                BS__EMS_COMPANY = new BS__EMS_COMPANY
                {
                    BS__EMS_VESTING_SCHEDULE = new List<BS__EMS_VESTING_SCHEDULE>
                    {
                        new BS__EMS_VESTING_SCHEDULE
                        {
                            VESTINGSCHEDULEID = 201,
                            VESTINGYEARS = 4
                        }
                    }
                },
                GRANTNUMBER = "1234",
                GRANTID = 123,
                COMPANYID = COMPANY_ID,
                VESTINGSCHEDULEID = 201,
                OPTIONTYPECODE = "ISO",
                POSTADOPTEXPALLOC = "S"
            });

            // Mock Award Data
            _dbContextMock.WithMockData(x => x.EMS_RS_AWARDS, new EMS_RS_AWARD
            {
                BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                {
                    STOCKOPTIONPLANID = 1,
                    EXPENSEALLOCATIONMETHOD = "S"
                },
                EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                {
                    EQUITYHOLDERID = 1,
                    FIRSTNAME = "John",
                    LASTNAME = "Doe",
                    OWNERNAME = "owner",
                    MIDDLENAME = "middle",
                    EQUITYHOLDERCODE = "code"
                },
                BS__EMS_COMPANY = new BS__EMS_COMPANY
                {
                    BS__EMS_VESTING_SCHEDULE = new List<BS__EMS_VESTING_SCHEDULE>
                    {
                        new BS__EMS_VESTING_SCHEDULE
                        {
                            VESTINGSCHEDULEID = 201,
                            VESTINGYEARS = 4
                        }
                    }
                },
                AWARDNUMBER = "1234",
                RSAWARDID = 123,
                COMPANYID = COMPANY_ID,
                POSTADOPTEXPALLOC = "G"
            });

            // Mock Lookup Category Data
            _dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_LOOKUP_CATEG, new EMS_EQUITYHOLDER_LOOKUP_CATEG
            {
                EQUITYHOLDERID = 1,
                LOOKUPCATEGORYID = (int)LookupCategory.ExperienceGroup,
                ASOFDATE = DateTime.UtcNow,
                BS__LOOKUP_VALUE = new BS__LOOKUP_VALUE { LOOKUPID = 301 }
            });

            // Mock Vesting Schedules Data
            _dbContextMock.WithMockData(x => x.BS__EMS_VESTING_SCHEDULES, new BS__EMS_VESTING_SCHEDULE
            {
                VESTINGSCHEDULEID = 201,
                VESTINGYEARS = 4
            });

            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, COMPANY_ID)
              .Returns(new IsFeatureEnabledResult(null, true, false, null));

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository, _oracleFunctions);
            var awardIds = new List<long> { 123 };
            var optionIds = new List<long> { 123 };
            var result = await sut.GetGrantInfo(COMPANY_ID, awardIds, optionIds);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(2);

            // Verify the AmortizationMethod for each entity
            result[0].AmortizationMethod.Should().Be("Straight Line");
            result[1].AmortizationMethod.Should().Be("Graded");
        }

        private static GrantRepository CreateSubjectUnderTest(
            IOracleContext oracleContext = null,
            IFeatureRepository featureRepository = null,
            IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null,
            IOracleFunctions oracleFunctions = null,
            AccountingEnumTranslator accountingEnumTranslator = null)
        {
            return new GrantRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository, oracleFunctions, accountingEnumTranslator);
        }
    }
}
