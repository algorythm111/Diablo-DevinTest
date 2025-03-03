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
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME"
                    }
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 2,
                    GRANTNUMBER = "Mock_Option_2",
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                        MIDDLENAME = "MIDDLENAME"
                    }
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 3,
                    GRANTNUMBER = "Mock_Option_3",
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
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
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                        OWNERNAME = "OWNERNAME",
                    }
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 4,
                    AWARDNUMBER = "Mock_Award_2",
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    }
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 5,
                    AWARDNUMBER = "Mock_Award_3",
                    COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
                    EMS_EQUITYHOLDER= new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_COMPANY_ID,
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
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, optionIds);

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
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, optionIds);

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
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_COMPANY_ID, awardIds, optionIds);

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
        private static BulkAccountingUpdateRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IFieldLevelRestrictionFilterRepository fieldLevelRestrictionFilterRepository = null)
        {
            return new BulkAccountingUpdateRepository(oracleContext, featureRepository, fieldLevelRestrictionFilterRepository);
        }

    }
}
