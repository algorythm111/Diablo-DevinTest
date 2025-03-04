using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Repositories;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class FairValueOverrideRepositoryTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepository;
        private const int AAA_DEMO_COMPANY_ID = 111751;

        public FairValueOverrideRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepository = Substitute.For<IFeatureRepository>();
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task GetFairValueOverridesAsync_Test(bool isPerformanceHybridEnabled)
        {
            // Arrange
            var companyId = AAA_DEMO_COMPANY_ID;
            var awardIds = new long[] { 1, 2, 3 };
            var optionIds = new long[] { 4, 5, 6 };

            var featureEnabledResult = new IsFeatureEnabledResult(
                new Feature { }, isPerformanceHybridEnabled, true, new List<int>() { 1, 2, 3 });

            _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, companyId)
                                      .Returns(featureEnabledResult);

            _dbContextMock.WithMockData(optionGrant => optionGrant.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT[]
            {
                 new BS__EMS_OPTION_GRANT { COMPANYID = companyId, GRANTID = 4, OPTIONTYPECODE = "PNQ", EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { FIRSTNAME = "John", LASTNAME = "Doe" } },
                new BS__EMS_OPTION_GRANT { COMPANYID = companyId, GRANTID = 5, OPTIONTYPECODE = "PNQ", EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { FIRSTNAME = "Jane", LASTNAME = "Smith" } }
            });
            _dbContextMock.WithMockData(awardGrant => awardGrant.EMS_RS_AWARDS, new EMS_RS_AWARD[]
            {
                 new EMS_RS_AWARD { COMPANYID = companyId, RSAWARDID = 1, RESTRICTEDSTOCKTYPECODE = "PSU", EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { FIRSTNAME = "Alice", LASTNAME = "Johnson" } },
                new EMS_RS_AWARD { COMPANYID = companyId, RSAWARDID = 2, RESTRICTEDSTOCKTYPECODE = "PSU", EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER { FIRSTNAME = "Bob", LASTNAME = "Brown" } }
            });

            _dbContextMock.WithMockData(optionFVDetails => optionFVDetails.EMS_OPTION_FAIR_VALUE_DETAILS, new EMS_OPTION_FAIR_VALUE_DETAILS[]
            {
                 new EMS_OPTION_FAIR_VALUE_DETAILS { GRANTID = 4, OPTFVID = 1, ASOFDATE = DateTime.Now, FAIRVALUE = 100, METRIC = 10, TRANCHEENDDATE = DateTime.Now },
                new EMS_OPTION_FAIR_VALUE_DETAILS { GRANTID = 5, OPTFVID = 2, ASOFDATE = DateTime.Now, FAIRVALUE = 200, METRIC = 11, TRANCHEENDDATE = DateTime.Now  }
            });
            _dbContextMock.WithMockData(awardFVDetails => awardFVDetails.EMS_RS_FAIR_VALUE_DETAILS, new EMS_RS_FAIR_VALUE_DETAILS[]
            {
                 new EMS_RS_FAIR_VALUE_DETAILS { AWARDID = 1, RSFVID = 1, ASOFDATE = DateTime.Now, FAIRVALUE = "300", METRIC =10, TRANCHEDATE = DateTime.Now  },
                new EMS_RS_FAIR_VALUE_DETAILS { AWARDID = 2, RSFVID = 2, ASOFDATE = DateTime.Now, FAIRVALUE = "400", METRIC =11, TRANCHEDATE = DateTime.Now  }
            });

            var repository = CreateSubjectUnderTest(_dbContextMock, _featureRepository);

            // Act
            var result = await repository.GetFairValueOverridesAsync(companyId, awardIds, optionIds);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(4, result.Count);
            Assert.Contains(result, r => r.FirstName == "John" && r.LastName == "Doe" && r.FairValue == 100);
            Assert.Contains(result, r => r.FirstName == "Jane" && r.LastName == "Smith" && r.FairValue == 200);
            Assert.Contains(result, r => r.FirstName == "Alice" && r.LastName == "Johnson" && r.FairValue == 300);
            Assert.Contains(result, r => r.FirstName == "Bob" && r.LastName == "Brown" && r.FairValue == 400);
            if (isPerformanceHybridEnabled)
            {
                Assert.Contains(result, r => r.Metric != null && r.VestDate != null);
            }
            else
            {
                Assert.Contains(result, r => r.Metric == null && r.VestDate == null);
            }
        }

        private static FairValueOverrideRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null)
        {
            return new FairValueOverrideRepository(oracleContext, featureRepository);
        }

    }
}
