using EM.BusinessLogic.Transactions;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.EquityHolderAttribute;
using EM.Entities.GrantAttribute;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    /// <summary>
    /// Unit test methods for Custom Attribute Filter Repository.
    /// </summary>
    [Trait("TestCategory", "UnitTest")]
    public class CustomAttributeFilterRepositoryTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private const int AAA_DEMO_COMPANYID = 111751;

        public CustomAttributeFilterRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
        }
        private static CustomAttributeFilterRepository CreateSubjectUnderTest(IOracleContext oracleContext = null)
        {
            return new CustomAttributeFilterRepository(oracleContext ?? Substitute.For<IOracleContext>());
        }
        /// <summary>
        /// Test for GetAwardsForCustomAttribute method in CustomAttributeFilterRepository.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetAwardsForCustomAttribute_Test()
        {
            // Arrange
            var grantAttributes = new List<CustomAttributeFilter>
            {
                new CustomAttributeFilter
                {
                    Attributeid = 1,
                    AttributeValues = new List<string> { "Value1", "Value2" }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            // Mock
            SetUpMockForGetAwards(_dbContextMock);

            // Act
            var result = await sut.GetAwardsForCustomAttribute(grantAttributes, AAA_DEMO_COMPANYID);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().BeGreaterThan(0);
        }

        private static void SetUpMockForGetAwards(IOracleContext dbContextMock)
        {
            dbContextMock.WithMockData(x => x.EMS_RS_AWARDS, new List<EMS_RS_AWARD>
            {
                new EMS_RS_AWARD
                {
                    RSAWARDID = 1,
                    EMS_GRANT_ATTRIBUTE_RS_AWARDS = new List<EMS_GRANT_ATTRIBUTE_RS_AWARD>
                    {
                        new EMS_GRANT_ATTRIBUTE_RS_AWARD
                        {
                            GrantAttributeId = 1,
                            CompanyId = AAA_DEMO_COMPANYID,
                            GrantAttributeValue = "Value1"
                        }
                    }
                }
            });
        }
        /// <summary>
        /// Test for GetFilteredEquityHolders method in CustomAttributeFilterRepository.
        /// </summary>
        /// <returns></returns>
        [Fact]
        public async Task GetFilteredEquityHolders_Test()
        {
            // Arrange
            var equityHolderFilters = new List<CustomAttributeFilter>
            {
                new CustomAttributeFilter
                {
                    Attributeid = 1,
                    AttributeValues = new List<string> { "Holder1" }
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock);

            // Mock
            SetUpMockForGetFilteredEquityHolders(_dbContextMock);

            // Act
            var result = await sut.GetFilteredEquityHolders(equityHolderFilters, AAA_DEMO_COMPANYID);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().BeGreaterThan(0);

        }

        private static void SetUpMockForGetFilteredEquityHolders(IOracleContext dbContextMock)
        {
            dbContextMock.WithMockData(x => x.EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING, new List<EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING>
            {
                new EMS_EQUITYHOLDER_ATTRIBUTE_EQUITYHOLDER_MAPPING
                {
                    EQUITYHOLDERID = 1,
                    EQUITYHOLDERATTRIBUTEID = 1,
                    EQUITYHOLDERATTRIBUTEVALUE = "Holder1",
                    COMPANYID = AAA_DEMO_COMPANYID
                }
            });
        }
    }
}
