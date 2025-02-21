using EM.BusinessLogic.BulkAccountingUpdate;
using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.BulkAccountingUpdate.Override.ExpenseOverride;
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
        private const int COMPANY_ID = 111751; // AAA Demo Company
        private const int USER_ID = 1;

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
            result[0].AmortizationMethod.Should().Be("Straight Line"); 
            result[1].AmortizationMethod.Should().Be("Graded"); 
        }

        [Fact]
        public async Task GetServicePeriodOverridesAsync_Test()
        {
            //Arrange.
            var awardIds = new long[] { 1, 4, 5 };
            var optionIds = new long[] { 1, 2, 3 };
            var systemDate = DateTime.Now;
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);

            // Mock

            _dbContextMock.WithMockData(optionGrant => optionGrant.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT[]
            {
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 1,
                    GRANTNUMBER = "Mock_Option_1",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME"
                    }
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 2,
                    GRANTNUMBER = "Mock_Option_2",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        MIDDLENAME = "MIDDLENAME"
                    }
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 3,
                    GRANTNUMBER = "Mock_Option_3",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        LASTNAME = "LASTNAME"
                    }
                }
            });

            _dbContextMock.WithMockData(awardGrant => awardGrant.EMS_RS_AWARDS, new EMS_RS_AWARD[]
            {
                new EMS_RS_AWARD
                {
                    RSAWARDID = 1,
                    AWARDNUMBER = "Mock_Award_1",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        OWNERNAME = "OWNERNAME",
                    }
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 4,
                    AWARDNUMBER = "Mock_Award_2",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    }
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 5,
                    AWARDNUMBER = "Mock_Award_3",
                    COMPANYID = COMPANY_ID,
                    EMS_EQUITYHOLDER= new EMS_EQUITYHOLDER
                    {
                        COMPANYID = COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME",
                        MIDDLENAME = "MIDDLENAME",
                        LASTNAME = "LASTNAME",
                        OWNERNAME = "OWNERNAME",
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    }
                }
            });

            _dbContextMock.WithMockData(servicePeriodOverride => servicePeriodOverride.EMS_SERVICE_PERIOD_OVERRIDES, new EMS_SERVICE_PERIOD_OVERRIDE[]
            {
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 1,
                    AWARDID = 1,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "N",
                    AWARDTYPE = "O"
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 2,
                    AWARDID = 2,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "O"
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 3,
                    AWARDID = 3,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "O"
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 4,
                    AWARDID = 1,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "N",
                    AWARDTYPE ="R"
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 5,
                    AWARDID = 4,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "R"
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 6,
                    AWARDID = 5,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "R"
                }
            });


            // Act
            var result = await sut.GetServicePeriodOverridesAsync(COMPANY_ID, awardIds, optionIds);

            // Assert.

            result.Count
                .Should()
                .Be(6);

            result.Count(x => x.UnamortizedExpense.ToUpper().Equals("N"))
                .Should()
                .Be(2);

            result.Count(x => x.UnamortizedExpense.ToUpper().Equals("Y"))
                .Should()
                .Be(4);
        }

        [Fact]
        public async Task AddExpenseOverridesAsync_Test()
        {
            //Arrange
            var expenseOverrideToCreate = new List<BulkExpenseOverride>
            {
                new BulkExpenseOverride
                {
                   AsOfDate = DateTime.Now,
                   CommonEquivalentExpenseToDate = 1,
                   ExpenseToDate = 1,
                   VestedExpense = 1,
                   FirstName = "FirstName",
                   LastName = "LastName",
                   MiddleName = "MiddleName",
                   OwnerName = "OwnerName",
                   EquityHolderCode = "1001",
                   GrantId = 123,
                   GrantNumber = "1234",
                   GrantType = "R",
                },
                new BulkExpenseOverride
                {
                   AsOfDate = DateTime.Now,
                   CommonEquivalentExpenseToDate = 1,
                   ExpenseToDate = 1,
                   VestedExpense = 1,
                   FirstName = "FirstName",
                   LastName = "LastName",
                   MiddleName = "MiddleName",
                   OwnerName = "OwnerName",
                   EquityHolderCode = "1001",
                   GrantId = 123,
                   GrantNumber = "1234",
                   GrantType = "O",
                }
            };
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);

            //Mock
            SetUpMockForExpenseOverrides(_dbContextMock);

            //Act
            var expenseOverrideAddResult = await sut.AddExpenseOverridesAsync(expenseOverrideToCreate, COMPANY_ID, USER_ID);

            //Assert
            expenseOverrideAddResult.Successful.Should().BeTrue();
            expenseOverrideAddResult.Errors.Count.Should().Be(0);
        }

        [Fact]
        public async Task DeleteExpenseOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _fieldLevelRestrictionFilterRepository);
            var bulkExpenseOverrideDelete = new List<BulkExpenseOverrideDelete>()
            {
                new BulkExpenseOverrideDelete {
                AsOfDate = DateTime.UtcNow,
                GrantId = 1,
                GrantType = "O"
                }
            };

            //Mock
            SetUpMockForExpenseOverrides(_dbContextMock);

            //Act
            var deleteExpenseOverrideResult = await sut.DeleteExpenseOverridesAsync(bulkExpenseOverrideDelete, COMPANY_ID);

            //Assert
            deleteExpenseOverrideResult.Successful.Should().BeTrue();
            deleteExpenseOverrideResult.Errors.Count.Should().Be(0);
        }

        private static void SetUpMockForExpenseOverrides(IOracleContext _dbContextMock) {
            _dbContextMock.WithMockData(x => x.EMS_OPT_EXP_OVR, new EMS_OPT_EXP_OVR
            {
                ASOFDATE = DateTime.Now,
                CEEXPENSETODATE = 1,
                EXPENSETODATE = 2,
                GRANTID = 123,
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
                RSAWARDID = 123,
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
        }

        private static BulkAccountingUpdateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new BulkAccountingUpdateRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository);
        }

    }
}
