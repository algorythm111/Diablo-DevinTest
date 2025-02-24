using EM.BusinessLogic.BulkAccountingUpdate.Override.ExpenseOverride;
using EM.BusinessLogic.BulkAccountingUpdate;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Securities;
using EM.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class ExpenseOverrideRepositoryTests
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepository;
        private const int AAA_DEMO_COMPANYID = 111751; 
        private const int USER_ID = 1;

        public ExpenseOverrideRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepository = Substitute.For<IFeatureRepository>();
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
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository);

            //Mock
            SetUpMockForExpenseOverrides(_dbContextMock);

            //Act
            var expenseOverrideAddResult = await sut.AddExpenseOverridesAsync(expenseOverrideToCreate, AAA_DEMO_COMPANYID, USER_ID);

            //Assert
            expenseOverrideAddResult.Successful.Should().BeTrue();
            expenseOverrideAddResult.Errors.Count.Should().Be(0);
        }

        [Fact]
        public async Task DeleteExpenseOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository);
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
            var deleteExpenseOverrideResult = await sut.DeleteExpenseOverridesAsync(bulkExpenseOverrideDelete, AAA_DEMO_COMPANYID);

            //Assert
            deleteExpenseOverrideResult.Successful.Should().BeTrue();
            deleteExpenseOverrideResult.Errors.Count.Should().Be(0);
        }

        private static void SetUpMockForExpenseOverrides(IOracleContext _dbContextMock)
        {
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
                    COMPANYID = AAA_DEMO_COMPANYID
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
                    COMPANYID = AAA_DEMO_COMPANYID
                }
            });
        }

        private static ExpenseOverrideRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null)
        {
            return new ExpenseOverrideRepository(oracleContext, featureRepository);
        }
    }
}
