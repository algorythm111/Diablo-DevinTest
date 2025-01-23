using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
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
        private const int COMPANY_ID = 111751; // AAA Demo Company

        public BulkAccountingUpdateRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _fieldLevelRestrictionFilterRepository = Substitute.For<IFieldLevelRestrictionFilterRepository>();
            _featureRepository = Substitute.For<IFeatureRepository>();
        }
        [Fact]
        public async Task GetExpenseOverrides_Test()
        {
            //Mock
            _dbContextMock.WithMockData(x => x.EMS_OPT_EXP_OVR, new EMS_OPT_EXP_OVR
            {
                ASOFDATE = DateTime.Now,
                CEEXPENSETODATE = 1,
                EXPENSETODATE = 2,
                GRANTID = 3,
                VESTEDEXPENSE = 4
            });
            _dbContextMock.WithMockData(x => x.EMS_RS_EXP_OVR, new EMS_RS_EXP_OVR
            {
                ASOFDATE = DateTime.Now,
                CEEXPENSETODATE = 1,
                EXPENSETODATE = 2,
                RSAWARDID = 3,
                VESTEDEXPENSE = 4
            });

            //Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);
            var awardIds = new List<int> { 1, 2 };
            var optionIds = new List<int> { 1, 2 };
            var result = await sut.GetExpenseOverrides(COMPANY_ID, awardIds, optionIds);

            //Assert
            result.Should().NotBeNull();

        }

        private static BulkAccountingUpdateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new BulkAccountingUpdateRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository);
        }

    }
}
