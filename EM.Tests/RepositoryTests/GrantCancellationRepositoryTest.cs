using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Translators;
using EM.Entities;
using EM.Entities.Accounting;
using EM.Entities.Awards;
using EM.Entities.Equityholders;
using EM.Entities.Plans;
using EM.Entities.Repositories;
using FluentAssertions;
using NSubstitute;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    [Trait("TestCategory", "UnitTest")]
    public class GrantCancellationRepositoryTest : BaseTest
    {
        private readonly IOracleContext _dbContextMock;
        private readonly IFeatureRepository _featureRepository;
        private readonly IAwardEnumTranslator _awardEnumTranslator;
        private const int COMPANY_ID = 111751; // AAA Demo Company

        public GrantCancellationRepositoryTest()
        {
            _dbContextMock = Substitute.For<IOracleContext>();
            _featureRepository = Substitute.For<IFeatureRepository>();
            _awardEnumTranslator = Substitute.For<IAwardEnumTranslator>();
        }

        [Fact]
        public async Task GetCancellationExpenseTreatment_Test()
        {
            //Arrange.
            var awardIds = new long[] { 1, 4, 5 };
            var optionIds = new long[] { 1, 2, 3 };
            var systemDate = DateTime.Now;
            var TRAN_CANC = "CANC";
            var TRAN_CANA = "CANA";
            var sut = CreateSubjectUnderTest(_dbContextMock, _featureRepository, _awardEnumTranslator);
            var isPerformanceHybridEnabled = _featureRepository.IsFeatureEnabled(FeatureCode.PerformanceHybridModel, COMPANY_ID)
              .Returns(new IsFeatureEnabledResult(null, true, false, null));

            //Mock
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
                    RESTRICTEDSTOCKTYPECODE="PSU",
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
                    RESTRICTEDSTOCKTYPECODE="PSU",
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
                     RESTRICTEDSTOCKTYPECODE="PSU",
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
            _dbContextMock.WithMockData(cancellationexpensetreatment => cancellationexpensetreatment.EMS_OPTION_CANCELLATIONS, new EMS_OPTION_CANCELLATION[]
           {
                new EMS_OPTION_CANCELLATION
                {
                     TRANSACTIONID=1,
                     VESTDATE=systemDate,
                     CANCTRANSACTIONNUMBER=542,
                     CLIENTSEQUENCENO="SEQ_1",
                     TRANSACTIONDATE=systemDate,
                     SHARESTRANSACTED=54.20M,
                     TRANSACTIONCODE=TRAN_CANA,
                     ENTRYDATE=systemDate,
                    VESTASOFDATE=systemDate,
                    GRANTID=2

                }
           });
            _dbContextMock.WithMockData(performaceschedule => performaceschedule.EMS_PERF_SCHEDULES, new EMS_PERF_SCHEDULE[]
                {
                new EMS_PERF_SCHEDULE
                {
                PERFSCHEDULEID=1001,
                AUTOGENERATED="N",
                HYBRIDMODEL="N"
                },

                 new EMS_PERF_SCHEDULE{
                PERFSCHEDULEID=1001,
                AUTOGENERATED="N",
                HYBRIDMODEL="Y"

                }
                });

            _dbContextMock.WithMockData(deucancellation => deucancellation.EMS_DEU_CANCELLATIONS, new EMS_DEU_CANCELLATION[]

                {
                    new EMS_DEU_CANCELLATION
                    {
                    SHARESCANCELLED=3.40M
                    },
                     new EMS_DEU_CANCELLATION
                    {
                    SHARESCANCELLED=1.40M
                    },
                      new EMS_DEU_CANCELLATION
                    {
                    SHARESCANCELLED=2.40M
                    }

                });

            _dbContextMock.WithMockData(cancellationExpensetreatment => cancellationExpensetreatment.EMS_RS_AWARD_CANCELLATIONS, new EMS_RS_AWARD_CANCELLATION[]
   {
        new EMS_RS_AWARD_CANCELLATION
        {
                     RSCANCELLATIONID=1,
                     VESTDATE=systemDate,
                   CANCTRANSACTIONNUMBER=543,
                    CLIENTSEQUENCENO="Seq_4",
                    CANCELLATIONDATE=systemDate,
                    SHARESCANCELLED=44.4M,
                    CANCELLATIONREASON=TRAN_CANC,
                    VESTASOFDATE=systemDate,
                    CANCELLATIONCOMMENT="Manual Cancellation",
                    RSAWARDID=1
        }
   });
            // Act
            var result = await sut.GetCancellationExpenseTreatmentAsync(COMPANY_ID, awardIds, optionIds);

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);  // Since 2 records (Option & Award) should be returned
            var firstResult = result.First();
            firstResult.CancellationId.Should().Be(1);
            firstResult.SharesCancelled.Should().Be(54.20M);
        }

        private static GrantCancellationRepository CreateSubjectUnderTest(IOracleContext oracleContext = null, IFeatureRepository featureRepository = null, IAwardEnumTranslator awardEnumTranslator = null)
        {
            return new GrantCancellationRepository(oracleContext, featureRepository, awardEnumTranslator);
        }


    }
}
