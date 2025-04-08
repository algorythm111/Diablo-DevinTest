using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.Entities;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Features;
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
    public class ServicePeriodOverrideRepositoryTests : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepository;
        private const int AAA_DEMO_COMPANY_ID = 111751; 

        public ServicePeriodOverrideRepositoryTests()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepository = Substitute.For<IFeatureRepository>();
        }
        [Fact]
        public async Task GetServicePeriodOverridesAsync_Test()
        {
            //Arrange.
            var awardIds = new long[] { 1, 4, 5 };
            var optionIds = new long[] { 1, 2, 3 };
            var systemDate = DateTime.Now;
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository);

            // Mock

            _dbContextMock.WithMockData(optionGrant => optionGrant.BS__EMS_OPTION_GRANTS, new BS__EMS_OPTION_GRANT[]
            {
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 1,
                    GRANTNUMBER = "Mock_Option_1",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME"
                    },
                    OPTIONTYPECODE = "NQSO"
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 2,
                    GRANTNUMBER = "Mock_Option_2",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        MIDDLENAME = "MIDDLENAME"
                    },
                    OPTIONTYPECODE = "NQSO"
                },
                new BS__EMS_OPTION_GRANT
                {
                    GRANTID = 3,
                    GRANTNUMBER = "Mock_Option_3",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        LASTNAME = "LASTNAME"
                    },
                    OPTIONTYPECODE = "NQSO"
                }
            });

            _dbContextMock.WithMockData(awardGrant => awardGrant.EMS_RS_AWARDS, new EMS_RS_AWARD[]
            {
                new EMS_RS_AWARD
                {
                    RSAWARDID = 1,
                    AWARDNUMBER = "Mock_Award_1",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        OWNERNAME = "OWNERNAME",
                    },
                    PERFSCHEDULEID = 1,
                    RESTRICTEDSTOCKTYPECODE = "PSS",
                    PERFAWARDTYPEID = 2
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 4,
                    AWARDNUMBER = "Mock_Award_2",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    },
                    PERFSCHEDULEID = 2,
                    RESTRICTEDSTOCKTYPECODE = "PSU",
                    PERFAWARDTYPEID = 2
                },
                new EMS_RS_AWARD
                {
                    RSAWARDID = 5,
                    AWARDNUMBER = "Mock_Award_3",
                    COMPANYID = AAA_DEMO_COMPANY_ID,
                    EMS_EQUITYHOLDER= new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        FIRSTNAME = "FIRSTNAME",
                        MIDDLENAME = "MIDDLENAME",
                        LASTNAME = "LASTNAME",
                        OWNERNAME = "OWNERNAME",
                        EQUITYHOLDERCODE = "EQUITYHOLDERCODE"
                    },
                    PERFSCHEDULEID = 3,
                    RESTRICTEDSTOCKTYPECODE = "PSS",
                    PERFAWARDTYPEID = 2
                }
            });

            _dbContextMock.WithMockData(performanceSchedule => performanceSchedule.EMS_PERF_SCHEDULES, new EMS_PERF_SCHEDULE[]
            {
                new EMS_PERF_SCHEDULE {
                AUTOGENERATED = "Y",
                HYBRIDMODEL = "Y",
                PERFSCHEDULEID = 1
                },
                new EMS_PERF_SCHEDULE
                {
                AUTOGENERATED = "Y",
                HYBRIDMODEL = "Y",
                PERFSCHEDULEID = 2
                },
                new EMS_PERF_SCHEDULE
                {
                AUTOGENERATED = "Y",
                HYBRIDMODEL = "Y",
                PERFSCHEDULEID = 3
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
                    AWARDTYPE ="R",
                    EMS_PERF_SCHEDULE = new EMS_PERF_SCHEDULE
                    {
                        SCHEDULENAME = "S1"
                    },
                    EMS_PERF_SEGMENT_METRIC = new EMS_PERF_SEGMENT_METRIC
                    {
                        METRICNAME = "M1",
                        UNIQUEMETRICID = 1
                    }
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 5,
                    AWARDID = 4,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "R",
                    EMS_PERF_SCHEDULE = new EMS_PERF_SCHEDULE
                    {
                        SCHEDULENAME = "S2"
                    },
                    EMS_PERF_SEGMENT_METRIC = new EMS_PERF_SEGMENT_METRIC
                    {
                        METRICNAME = "M2",
                        UNIQUEMETRICID = 2
                    }
                },
                new EMS_SERVICE_PERIOD_OVERRIDE
                {
                    SERVICEPERIODOVERRIDEID = 6,
                    AWARDID = 5,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "Y",
                    AWARDTYPE = "R",
                    EMS_PERF_SCHEDULE = new EMS_PERF_SCHEDULE
                    {
                        SCHEDULENAME = "S3"
                    },
                    EMS_PERF_SEGMENT_METRIC = new EMS_PERF_SEGMENT_METRIC
                    {
                        METRICNAME = "M3",
                        UNIQUEMETRICID = 3
                    }
                }
            });
            _dbContextMock.WithMockData(c => c.EMS_FEATURES, new EMS_FEATURE
            {
                FEATUREID = 201,
                DESCRIPTION = "Performance Hybrid",
                FEATURECODE = FeatureCode.PerformanceHybridModel.ToString(),
                EMS_FEATURE_COMPANY = new List<EMS_FEATURE_COMPANY>
                { 
                    new EMS_FEATURE_COMPANY
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID,
                        ENABLED = "Y",
                    }
                },
                EMS_FEATURE_PARTNER = new List<EMS_FEATURE_PARTNER>
                {
                    new EMS_FEATURE_PARTNER
                    {
                        ENABLED = "Y",
                        EMS_FEATURE_PARTNER_ISSUER = new List<EMS_FEATURE_PARTNER_ISSUER>()
                        {
                            new EMS_FEATURE_PARTNER_ISSUER()
                            {
                                ENABLED = "Y",
                                COMPANYID = AAA_DEMO_COMPANY_ID,
                            }
                        },
                    }
                }
            });

            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, AAA_DEMO_COMPANY_ID)
              .Returns(new IsFeatureEnabledResult(null, true, false, null));

            // Act
            var result = await sut.GetServicePeriodOverridesAsync(AAA_DEMO_COMPANY_ID, awardIds, optionIds);

            // Assert.

            result.Count
                .Should()
                .Be(6);
        }

        [Fact]
        public async Task DeleteServicePeriodOverridesAsync_Test()
        {
            //Arrange
            var sut = CreateSubjectUnderTest(_dbContextMock);
            long[] overrideIds = new long[] { 1 };
            var systemDate = DateTime.Now;

            //Mock
            _dbContextMock.WithMockData(servicePeriodOverride => servicePeriodOverride.EMS_SERVICE_PERIOD_OVERRIDES, new EMS_SERVICE_PERIOD_OVERRIDE
            {
                    SERVICEPERIODOVERRIDEID = 1,
                    AWARDID = 1,
                    ASOFDATE = systemDate,
                    SERVICEPERIODBEGINDATE = systemDate,
                    SERVICEPERIODENDDATE = systemDate,
                    RECOGNIZEUNAMTEXP = "N",
                    AWARDTYPE = "O",
                    EMS_EQUITYHOLDER = new EMS_EQUITYHOLDER
                    {
                        COMPANYID = AAA_DEMO_COMPANY_ID
                    }
            });


            //Act
            var deleteServicePeriodOverrideResult = await sut.DeleteServicePeriodOverridesAsync(overrideIds, AAA_DEMO_COMPANY_ID);

            //Assert
            deleteServicePeriodOverrideResult.Successful.Should().BeTrue();
            deleteServicePeriodOverrideResult.Errors.Count.Should().Be(0);
        }

        private static ServicePeriodOverrideRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null/*, IOracleFunctions oracleFunctions = null*/)
        {
            return new ServicePeriodOverrideRepository(oracleContext, featureRepository/*, oracleFunctions*/);
        }
    }
}
