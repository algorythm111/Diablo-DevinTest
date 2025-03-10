using System;
using System.Linq;
using System.Threading.Tasks;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Features;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ForfeitureRepositoryTest
    {
        private readonly IOracleContext _dbContextMock;
        private const int AAA_DEMO_COMPANY_ID = 111751;
        private readonly IFeatureRepository _featureRepository;
        public ForfeitureRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepository = Substitute.For<IFeatureRepository>();
        }
        [Fact]
        public async Task GetforfeitureRateOverrideAsync_Test()
        {
            //Arrange.
            var awardIds = new long[] { 1, 4, 5 };
            var optionIds = new long[] { 1, 2, 3 };
            var systemDate = DateTime.Now;
            var sut = CreateSubjectUnderTest(_dbContextMock,_featureRepository);
            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, AAA_DEMO_COMPANY_ID)
              .Returns(new IsFeatureEnabledResult(null, true, false, null));
            // Mock

            _dbContextMock.WithMockData(optionGrant => optionGrant.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT[]
            {
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 1,
                    GRANTNUMBER = "Mock_Option_1",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    OPTIONTYPECODE="SSAR",
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME"
                    }
                },

            });

            _dbContextMock.WithMockData(awardGrant => awardGrant.EMS_RS_AWARDS, new EMS_RS_AWARD[]
            {
                new EMS_RS_AWARD
                {
                    RSAWARDID = 5,
                    AWARDNUMBER = "Mock_Award_3",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    RESTRICTEDSTOCKTYPECODE="CPSU",
                    EMS_EQUITYHOLDER= new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME",
                        MIDDLENAME = "MIDDLENAME",
                        LASTNAME = "LASTNAME",
                        OWNERNAME = "OWNERNAME",
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    }
                }
            });

            _dbContextMock.WithMockData(forfeitureRateOverride => forfeitureRateOverride.EMS_FORFEITURE_EXP_PERCENTAGES, new EMS_FORFEITURE_EXP_PERCENTAGE[]
            {
                new EMS_FORFEITURE_EXP_PERCENTAGE
                {
                    FORFEITUREEXPPCTID=1,
                    FORFEITUREPCT=4.6M,
                    VESTINGDATE=systemDate,
                    METRICNUMBER=1,
                    AWARDTYPE="SSAR",
                    ASOFDATE=systemDate,
                    AWARDID=1
                },
                new EMS_FORFEITURE_EXP_PERCENTAGE
                {
                    FORFEITUREEXPPCTID=2,
                    FORFEITUREPCT=4.5M,
                    VESTINGDATE=systemDate,
                    METRICNUMBER=2,
                    AWARDTYPE="CPSU",
                    ASOFDATE=systemDate,
                    AWARDID=5
                },
              });

            // Act
            var result = await sut.GetForfeitureRateOverrideAsync(AAA_DEMO_COMPANY_ID, awardIds, optionIds);

            // Assert.

            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            var firstResult = result.First();
            firstResult.ForfeitureRateId.Should().Be(2);
            firstResult.ForfeiturePercentage.Should().Be(4.5M);


        }
        private static ForfeitureRateOverrideRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null)
        {
            return new ForfeitureRateOverrideRepository(oracleContext, featureRepository);
        }
    }
}
