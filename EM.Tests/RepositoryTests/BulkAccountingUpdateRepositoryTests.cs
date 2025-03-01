using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class BulkAccountingUpdateRepositoryTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFieldLevelRestrictionFilterRepository _fieldLevelRestrictionFilterRepository;
        private readonly IFeatureRepository _featureRepository;
        private const int AAA_DEMO_COMPANY_COMPANY_ID = 111751;

        public BulkAccountingUpdateRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _fieldLevelRestrictionFilterRepository = Substitute.For<IFieldLevelRestrictionFilterRepository>();
            _featureRepository = Substitute.For<IFeatureRepository>();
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
                GRANTNUMBER = "1234",
                GRANTID = 123,
                COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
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
                AWARDNUMBER = "1234",
                RSAWARDID = 123,
                COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                POSTADOPTEXPALLOC = "G"
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);
            var awardIds = new List<long> { 123 };
            var optionIds = new List<long> { 123 };
            var result = await sut.GetGrantInfo(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, optionIds);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(2);

            // Verify the AmortizationMethod for each entity
            result[0].AmortizationMethod.Should().Be("Straight Line");
            result[1].AmortizationMethod.Should().Be("Graded");
        }

        private static BulkAccountingUpdateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new BulkAccountingUpdateRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository);
        }

    }
}
