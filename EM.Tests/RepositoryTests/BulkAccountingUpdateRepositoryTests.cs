using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using EM.Entities.Securities;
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
            _dbContextMock.WithMockData(x => x.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT
            {
                BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                {
                    STOCKOPTIONPLANID = 1,
                    BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                    {
                        SECURITYID = 1,
                        STOCKEXCHANGECURRENCY = "USD"
                    }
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
                COMPANYID = COMPANY_ID
            });

            _dbContextMock.WithMockData(x => x.EMS_RS_AWARDS, new EMS_RS_AWARD
            {
                BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                {
                    STOCKOPTIONPLANID = 1,
                    BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                    {
                        SECURITYID = 1,
                        STOCKEXCHANGECURRENCY = "USD"
                    }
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
                COMPANYID = COMPANY_ID
            });

            _dbContextMock.WithMockData(x => x.EMS_OPT_EXP_OVR, new EMS_OPT_EXP_OVR
            {
                ASOFDATE = DateTime.Now,
                CEEXPENSETODATE = 1,
                EXPENSETODATE = 2,
                GRANTID = 3,
                VESTEDEXPENSE = 4,
                BS__EMS_OPTION_GRANT = new BS__EMS_OPTION_GRANT
                {
                    BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 1,
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                        {
                            SECURITYID = 1,
                            STOCKEXCHANGECURRENCY = "USD"
                        }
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
                    COMPANYID = COMPANY_ID
                }
            });


            _dbContextMock.WithMockData(x => x.EMS_RS_EXP_OVR, new EMS_RS_EXP_OVR
            {
                ASOFDATE = DateTime.Now,
                CEEXPENSETODATE = 1,
                EXPENSETODATE = 2,
                RSAWARDID = 3,
                VESTEDEXPENSE = 4,
                EMS_RS_AWARD = new EMS_RS_AWARD
                {
                    BS__EMS_STOCK_OPTION_PLAN = new BS__EMS_STOCK_OPTION_PLAN
                    {
                        STOCKOPTIONPLANID = 1,
                        BS__EMS_SECURITIES = new BS__EMS_SECURITIES
                        {
                            SECURITYID = 1,
                            STOCKEXCHANGECURRENCY = "USD"
                        }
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
                    COMPANYID = COMPANY_ID
                }
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);
            var awardIds = new List<long> { 3 };  
            var optionIds = new List<long> { 3 }; 
            var result = await sut.GetExpenseOverrides(COMPANY_ID, awardIds, optionIds);

            // Assert
            result.Should().NotBeNull();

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
                COMPANYID = COMPANY_ID,
                POSTADOPTEXPALLOC = "S",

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
                COMPANYID = COMPANY_ID,
                POSTADOPTEXPALLOC = "G"
            });

            // Act
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);
            var awardIds = new List<long> { 123 };
            var optionIds = new List<long> { 123 };
            var result = await sut.GetGrantInfo(COMPANY_ID, awardIds, optionIds);

            // Assert
            result.Should().NotBeNull();
            result.Count.Should().Be(2);

            // Verify the AmortizationMethod for each entity
            result[0].AmortizationMethod.Should().Be("Straight-Line"); // Updated to match the full string
            result[1].AmortizationMethod.Should().Be("Graded"); // Updated to match the full string
        }



        private static BulkAccountingUpdateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new BulkAccountingUpdateRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository);
        }

    }
}
